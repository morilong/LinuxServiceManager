using LinuxServiceManager.Models;
using LinuxServiceManager.Interfaces;
using Microsoft.Extensions.Logging;
using System.Diagnostics;
using System.Text;
using System.Text.RegularExpressions;

namespace LinuxServiceManager.Services
{
    /// <summary>
    /// 系统状态服务
    /// </summary>
    public class SystemStatusService
    {
        private readonly ILogger<SystemStatusService> _logger;
        private readonly IServiceQueryService _serviceQueryService;

        public SystemStatusService(ILogger<SystemStatusService> logger, IServiceQueryService serviceQueryService)
        {
            _logger = logger;
            _serviceQueryService = serviceQueryService;
        }

        /// <summary>
        /// 获取系统状态信息
        /// </summary>
        public async Task<SystemStatus> GetSystemStatusAsync()
        {
            try
            {
                _logger.LogInformation("开始获取系统状态信息");

                var systemStatus = new SystemStatus();

                // 获取服务统计信息
                await PopulateServiceStatisticsAsync(systemStatus);

                // 获取系统资源使用情况
                await PopulateSystemResourceUsageAsync(systemStatus);

                // 获取系统运行时间
                await PopulateSystemUptimeAsync(systemStatus);

                systemStatus.LastUpdated = DateTime.Now;

                _logger.LogInformation("成功获取系统状态信息");
                return systemStatus;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "获取系统状态信息失败");
                return new SystemStatus();
            }
        }

        /// <summary>
        /// 获取系统基本信息
        /// </summary>
        public async Task<SystemInfo> GetSystemInfoAsync()
        {
            try
            {
                _logger.LogInformation("开始获取系统基本信息");

                var systemInfo = new SystemInfo();

                // 获取主机名
                systemInfo.HostName = await ExecuteCommandAsync("hostname") ?? "Unknown";

                // 获取操作系统信息
                var osInfo = await ExecuteCommandAsync("uname -s -r") ?? "";
                var osParts = osInfo.Split(' ', StringSplitOptions.RemoveEmptyEntries);
                if (osParts.Length >= 2)
                {
                    systemInfo.OperatingSystem = osParts[0];
                    systemInfo.OSVersion = osParts[1];
                }

                // 获取系统架构
                systemInfo.Architecture = await ExecuteCommandAsync("uname -m") ?? "Unknown";

                // 获取 CPU 核心数
                var cpuInfo = await ExecuteCommandAsync("nproc");
                if (int.TryParse(cpuInfo, out var cores))
                {
                    systemInfo.CpuCores = cores;
                }

                // 获取内存信息
                await PopulateMemoryInfoAsync(systemInfo);

                _logger.LogInformation("成功获取系统基本信息");
                return systemInfo;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "获取系统基本信息失败");
                return new SystemInfo();
            }
        }

        /// <summary>
        /// 填充服务统计信息
        /// </summary>
        private async Task PopulateServiceStatisticsAsync(SystemStatus systemStatus)
        {
            try
            {
                var services = await _serviceQueryService.GetServicesAsync();

                systemStatus.TotalServices = services.Count;
                systemStatus.RunningServices = services.Count(s => s.IsActive);
                systemStatus.StoppedServices = services.Count(s => !s.IsActive && s.Status != "failed");
                systemStatus.FailedServices = services.Count(s => s.Status == "failed");
                systemStatus.EnabledServices = services.Count(s => s.IsEnabled);
                systemStatus.CustomServices = services.Count(s => s.IsCustomService);

                _logger.LogInformation("服务统计信息: 总数={Total}, 运行={Running}, 停止={Stopped}, 失败={Failed}, 自定义={Custom}",
                    systemStatus.TotalServices, systemStatus.RunningServices, systemStatus.StoppedServices,
                    systemStatus.FailedServices, systemStatus.CustomServices);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "获取服务统计信息失败");
            }
        }

        /// <summary>
        /// 填充系统资源使用情况
        /// </summary>
        private async Task PopulateSystemResourceUsageAsync(SystemStatus systemStatus)
        {
            try
            {
                // 获取系统负载
                var loadOutput = await ExecuteCommandAsync("cat /proc/loadavg");
                if (!string.IsNullOrEmpty(loadOutput))
                {
                    var parts = loadOutput.Split(' ', StringSplitOptions.RemoveEmptyEntries);
                    if (parts.Length >= 3)
                    {
                        systemStatus.SystemLoad = $"{parts[0]} {parts[1]} {parts[2]}";
                    }
                }

                // 获取内存使用率
                var memOutput = await ExecuteCommandAsync("cat /proc/meminfo");
                if (!string.IsNullOrEmpty(memOutput))
                {
                    var memTotalMatch = Regex.Match(memOutput, @"MemTotal:\s+(\d+)");
                    var memAvailableMatch = Regex.Match(memOutput, @"MemAvailable:\s+(\d+)");

                    if (memTotalMatch.Success && memAvailableMatch.Success)
                    {
                        var totalKb = long.Parse(memTotalMatch.Groups[1].Value);
                        var availableKb = long.Parse(memAvailableMatch.Groups[1].Value);
                        systemStatus.MemoryUsagePercent = ((double)(totalKb - availableKb) / totalKb) * 100;
                    }
                }

                // 获取磁盘使用率（根目录）
                var diskOutput = await ExecuteCommandAsync("df -h /");
                if (!string.IsNullOrEmpty(diskOutput))
                {
                    var lines = diskOutput.Split('\n', StringSplitOptions.RemoveEmptyEntries);
                    if (lines.Length >= 2)
                    {
                        var parts = Regex.Split(lines[1], @"\s+");
                        if (parts.Length >= 5)
                        {
                            var usageStr = parts[4].TrimEnd('%');
                            if (int.TryParse(usageStr, out var usage))
                            {
                                systemStatus.DiskUsagePercent = usage;
                            }
                        }
                    }
                }

                // 获取 CPU 使用率（通过 top 命令获取）
                var cpuOutput = await ExecuteCommandAsync("top -bn1 | grep 'Cpu(s)'");
                if (!string.IsNullOrEmpty(cpuOutput))
                {
                    var cpuMatch = Regex.Match(cpuOutput, @"(\d+\.?\d*)\s*%us");
                    if (cpuMatch.Success)
                    {
                        if (double.TryParse(cpuMatch.Groups[1].Value, out var cpuUsage))
                        {
                            systemStatus.CpuUsagePercent = cpuUsage;
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "获取系统资源使用情况失败");
            }
        }

        /// <summary>
        /// 填充系统运行时间
        /// </summary>
        private async Task PopulateSystemUptimeAsync(SystemStatus systemStatus)
        {
            try
            {
                var uptimeOutput = await ExecuteCommandAsync("uptime -p");
                if (!string.IsNullOrEmpty(uptimeOutput))
                {
                    systemStatus.SystemUptime = uptimeOutput
                        .Replace("up ", "").Trim()
                        .Replace("days", "天")
                        .Replace("hour", "小时")
                        .Replace("minutes", "分钟");
                }
                else
                {
                    // 备用方法：读取 /proc/uptime
                    var procUptime = await ExecuteCommandAsync("cat /proc/uptime");
                    if (!string.IsNullOrEmpty(procUptime))
                    {
                        var parts = procUptime.Split(' ', StringSplitOptions.RemoveEmptyEntries);
                        if (parts.Length > 0 && double.TryParse(parts[0], out var uptimeSeconds))
                        {
                            var timeSpan = TimeSpan.FromSeconds(uptimeSeconds);
                            systemStatus.SystemUptime = FormatUptime(timeSpan);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "获取系统运行时间失败");
            }
        }

        /// <summary>
        /// 填充内存信息
        /// </summary>
        private async Task PopulateMemoryInfoAsync(SystemInfo systemInfo)
        {
            try
            {
                var memOutput = await ExecuteCommandAsync("cat /proc/meminfo");
                if (!string.IsNullOrEmpty(memOutput))
                {
                    var memTotalMatch = Regex.Match(memOutput, @"MemTotal:\s+(\d+)\s+kB");
                    var memAvailableMatch = Regex.Match(memOutput, @"MemAvailable:\s+(\d+)\s+kB");

                    if (memTotalMatch.Success)
                    {
                        systemInfo.TotalMemory = long.Parse(memTotalMatch.Groups[1].Value) * 1024; // 转换为字节
                    }

                    if (memAvailableMatch.Success)
                    {
                        systemInfo.AvailableMemory = long.Parse(memAvailableMatch.Groups[1].Value) * 1024; // 转换为字节
                    }
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "获取内存信息失败");
            }
        }

        /// <summary>
        /// 格式化运行时间
        /// </summary>
        private string FormatUptime(TimeSpan uptime)
        {
            var days = uptime.Days;
            var hours = uptime.Hours;
            var minutes = uptime.Minutes;

            var parts = new List<string>();

            if (days > 0)
            {
                parts.Add($"{days}天");
            }

            if (hours > 0)
            {
                parts.Add($"{hours}小时");
            }

            if (minutes > 0)
            {
                parts.Add($"{minutes}分钟");
            }

            return parts.Count > 0 ? string.Join(" ", parts) : "不到1分钟";
        }

        /// <summary>
        /// 执行系统命令并返回输出
        /// </summary>
        private async Task<string?> ExecuteCommandAsync(string command)
        {
            try
            {
                var startInfo = new ProcessStartInfo
                {
                    FileName = "/bin/bash",
                    Arguments = $"-c \"{command}\"",
                    RedirectStandardOutput = true,
                    RedirectStandardError = true,
                    UseShellExecute = false,
                    CreateNoWindow = true,
                    StandardOutputEncoding = Encoding.UTF8
                };

                using var process = Process.Start(startInfo);
                if (process == null)
                {
                    _logger.LogWarning("无法启动进程: {Command}", command);
                    return null;
                }

                var output = await process.StandardOutput.ReadToEndAsync();
                await process.WaitForExitAsync();

                if (process.ExitCode == 0)
                {
                    return output?.Trim();
                }
                else
                {
                    _logger.LogWarning("命令执行失败: {Command}, 退出码: {ExitCode}", command, process.ExitCode);
                    return null;
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "执行命令时出错: {Command}", command);
                return null;
            }
        }
    }
}