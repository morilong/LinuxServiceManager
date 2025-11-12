using LinuxServiceManager.Configuration;
using LinuxServiceManager.Interfaces;
using LinuxServiceManager.Models;
using Microsoft.Extensions.Options;
using System.Text.RegularExpressions;

namespace LinuxServiceManager.Services
{
    /// <summary>
    /// 服务日志查看服务
    /// </summary>
    public partial class ServiceLogService : IServiceLogService
    {
        private readonly ILogger<ServiceLogService> _logger;
        private readonly ISystemdCommandExecutor _commandExecutor;

        public ServiceLogService(
            ILogger<ServiceLogService> logger,
            ISystemdCommandExecutor commandExecutor)
        {
            _logger = logger;
            _commandExecutor = commandExecutor;
        }

        /// <summary>
        /// 获取服务日志
        /// </summary>
        public async Task<LogQueryResponse> GetServiceLogsAsync(LogQueryRequest request)
        {
            try
            {
                _logger.LogInformation("获取服务日志: {ServiceName}, 级别: {Level}, 行数: {Lines}",
                    request.ServiceName, request.Level, request.Lines);

                // 构建 journalctl 命令
                var arguments = BuildJournalctlArguments(request.ServiceName, request);

                // 执行命令
                var result = await _commandExecutor.ExecuteCommandAsync("journalctl", arguments);

                if (!result.Success)
                {
                    _logger.LogError("获取服务日志失败: {ServiceName}, 错误: {Error}", request.ServiceName, result.ErrorMessage);
                    return new LogQueryResponse
                    {
                        Success = false,
                        ErrorMessage = result.ErrorMessage,
                        ServiceName = request.ServiceName
                    };
                }

                // 解析日志输出
                var logEntries = ParseJournalctlOutput(result.Output ?? string.Empty, request.ServiceName);

                _logger.LogInformation("成功获取服务日志: {ServiceName}, 级别: {Level}, 条数: {Count}",
                    request.ServiceName, request.Level, logEntries.Count);

                return new LogQueryResponse
                {
                    Success = true,
                    LogEntries = logEntries,
                    TotalCount = logEntries.Count,
                    ServiceName = request.ServiceName
                };
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "获取服务日志时出错: {ServiceName}", request.ServiceName);
                return new LogQueryResponse
                {
                    Success = false,
                    ErrorMessage = ex.Message,
                    ServiceName = request.ServiceName
                };
            }
        }

        /// <summary>
        /// 获取实时服务日志流
        /// </summary>
        public async Task<LogQueryResponse> GetServiceLogsRealTimeAsync(string serviceName)
        {
            var request = new LogQueryRequest
            {
                ServiceName = serviceName,
                Lines = 50, // 实时日志显示最近50条
                Follow = true
            };

            return await GetServiceLogsAsync(request);
        }

        /// <summary>
        /// 获取服务日志统计信息
        /// </summary>
        public async Task<LogStatistics> GetServiceLogStatisticsAsync(string serviceName)
        {
            try
            {
                // 获取最近1000条日志进行统计
                var request = new LogQueryRequest
                {
                    ServiceName = serviceName,
                    Lines = 1000
                };

                var response = await GetServiceLogsAsync(request);

                var statistics = new LogStatistics
                {
                    ServiceName = serviceName,
                    TotalEntries = response.LogEntries.Count
                };

                // 统计各日志级别
                foreach (var entry in response.LogEntries)
                {
                    if (statistics.LevelCounts.ContainsKey(entry.Level))
                    {
                        statistics.LevelCounts[entry.Level]++;
                    }
                    else
                    {
                        statistics.LevelCounts[entry.Level] = 1;
                    }
                }

                // 计算时间范围
                if (response.LogEntries.Any())
                {
                    statistics.EarliestTimestamp = response.LogEntries.Min(e => e.Timestamp);
                    statistics.LatestTimestamp = response.LogEntries.Max(e => e.Timestamp);
                }

                _logger.LogDebug("获取服务日志统计: {ServiceName}, 总条目: {Total}, 级别: {Levels}",
                    serviceName, statistics.TotalEntries, statistics.LevelCounts.Count);

                return statistics;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "获取服务日志统计时出错: {ServiceName}", serviceName);
                return new LogStatistics
                {
                    ServiceName = serviceName,
                    TotalEntries = 0
                };
            }
        }

        #region Private Methods

        /// <summary>
        /// 构建 journalctl 命令参数
        /// </summary>
        private string BuildJournalctlArguments(string serviceName, LogQueryRequest request)
        {
            var arguments = new List<string>
            {
                $"-u {serviceName}",
                $"--lines={request.Lines}",
                "--no-pager",
                "--output=short-iso",
                "--reverse"  // 倒序显示，最新的在最前面
            };

            // 添加日志级别过滤
            if (request.Level.HasValue)
            {
                var levelArg = request.Level.Value switch
                {
                    Models.LogLevel.Emergency => "0",
                    Models.LogLevel.Alert => "1",
                    Models.LogLevel.Critical => "2",
                    Models.LogLevel.Error => "3",
                    Models.LogLevel.Warning => "4",
                    Models.LogLevel.Notice => "5",
                    Models.LogLevel.Info => "6",
                    Models.LogLevel.Debug => "7",
                    _ => "7"
                };
                arguments.Add($"--priority={levelArg}");
            }

            // 添加时间范围过滤
            if (request.Since.HasValue)
            {
                arguments.Add($"--since=\"{request.Since.Value:yyyy-MM-dd HH:mm:ss}\"");
            }

            if (request.Until.HasValue)
            {
                arguments.Add($"--until=\"{request.Until.Value:yyyy-MM-dd HH:mm:ss}\"");
            }

            // 添加搜索关键词
            if (!string.IsNullOrEmpty(request.SearchKeyword))
            {
                arguments.Add($"--grep={request.SearchKeyword}");
            }

            // 添加实时跟踪
            if (request.Follow)
            {
                arguments.Add("--follow");
            }

            var strArgs = string.Join(" ", arguments);
            _logger.LogInformation("journalctl 命令参数：" + strArgs);

            return strArgs;
        }

        /// <summary>
        /// 解析 journalctl 输出
        /// </summary>
        private List<LogEntry> ParseJournalctlOutput(string output, string serviceName)
        {
            var logEntries = new List<LogEntry>();
            var lines = output.Split('\n', StringSplitOptions.RemoveEmptyEntries);

            foreach (var line in lines)
            {
                try
                {
                    var logEntry = ParseJournalctlLine(line, serviceName);
                    if (logEntry != null)
                    {
                        logEntries.Add(logEntry);
                    }
                }
                catch (Exception ex)
                {
                    _logger.LogWarning(ex, "解析日志行失败: {Line}", line);
                }
            }

            return logEntries;
        }

        /// <summary>
        /// 解析单行 journalctl 输出
        /// </summary>
        private LogEntry? ParseJournalctlLine(string line, string serviceName)
        {
            if (string.IsNullOrWhiteSpace(line))
                return null;

            var match = JournalctlLineRegex().Match(line);
            if (!match.Success)
                return null;

            var timestampStr = match.Groups["timestamp"].Value;
            var hostname = match.Groups["hostname"].Value;
            var service = match.Groups["service"].Value;
            var pidStr = match.Groups["pid"].Value;
            var message = match.Groups["message"].Value;

            // 解析时间戳
            DateTime timestamp;
            if (!DateTime.TryParse(timestampStr, out timestamp))
            {
                timestamp = DateTime.Now;
            }

            // 解析进程ID
            int? pid = null;
            if (int.TryParse(pidStr, out var tempPid))
            {
                pid = tempPid;
            }

            // 解析日志级别（从消息中提取）
            var level = ParseLogLevelFromMessage(message);

            return new LogEntry
            {
                Timestamp = timestamp,
                Level = level,
                ServiceName = serviceName,
                Message = message.Trim(),
                ProcessId = pid,
                RawLine = line
            };
        }

        /// <summary>
        /// 从消息中解析日志级别
        /// </summary>
        private Models.LogLevel ParseLogLevelFromMessage(string message)
        {
            var lowerMessage = message.ToLowerInvariant();

            if (lowerMessage.Contains("emerg")) return Models.LogLevel.Emergency;
            if (lowerMessage.Contains("alert")) return Models.LogLevel.Alert;
            if (lowerMessage.Contains("crit")) return Models.LogLevel.Critical;
            if (lowerMessage.Contains("err")) return Models.LogLevel.Error;
            if (lowerMessage.Contains("warn")) return Models.LogLevel.Warning;
            if (lowerMessage.Contains("notice")) return Models.LogLevel.Notice;
            if (lowerMessage.Contains("debug")) return Models.LogLevel.Debug;

            return Models.LogLevel.Info; // 默认为 Info 级别
        }

        #endregion

        #region Regex Patterns

        [GeneratedRegex(@"^(?<timestamp>[^\s]+)\s+(?<hostname>[^\s]+)\s+(?<service>[^\[]+)\[(?<pid>\d+)\]:\s*(?<message>.*)$")]
        private static partial Regex JournalctlLineRegex();

        #endregion
    }
}