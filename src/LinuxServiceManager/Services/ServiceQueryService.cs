using LinuxServiceManager.Configuration;
using LinuxServiceManager.Interfaces;
using LinuxServiceManager.Models;
using Microsoft.Extensions.Options;
using System.Text.RegularExpressions;

namespace LinuxServiceManager.Services
{
    /// <summary>
    /// 服务查询服务
    /// </summary>
    public partial class ServiceQueryService : IServiceQueryService
    {
        private readonly ILogger<ServiceQueryService> _logger;
        private readonly SystemdServiceSettings _settings;
        private readonly ISystemdCommandExecutor _commandExecutor;

        public ServiceQueryService(
            ILogger<ServiceQueryService> logger,
            IOptions<SystemdServiceSettings> settings,
            ISystemdCommandExecutor commandExecutor)
        {
            _logger = logger;
            _settings = settings.Value;
            _commandExecutor = commandExecutor;
        }

        /// <summary>
        /// 获取所有服务列表
        /// </summary>
        public async Task<List<SystemdServiceInfo>> GetServicesAsync()
        {
            try
            {
                var result = await _commandExecutor.ExecuteCommandAsync("systemctl", "list-units --type=service --all --no-pager --no-legend");
                if (!result.Success)
                {
                    _logger.LogError("获取服务列表失败: {Error}", result.ErrorMessage);
                    return new List<SystemdServiceInfo>();
                }

                var services = ParseServiceList(result.Output ?? string.Empty);

                // 获取自启动状态
                await LoadEnabledStatusAsync(services);

                // 标记自定义服务
                MarkCustomServices(services);

                // 添加自定义目录中存在但未被 systemd 识别的服务
                await AddUnloadedCustomServicesAsync(services);

                _logger.LogInformation("成功获取服务列表，共 {Count} 个服务", services.Count);
                return services;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "获取服务列表时出错");
                return new List<SystemdServiceInfo>();
            }
        }

        /// <summary>
        /// 获取服务状态
        /// </summary>
        public async Task<ServiceOperationResult> GetServiceStatusAsync(string serviceName)
        {
            return await _commandExecutor.ExecuteServiceCommandAsync(serviceName, "status");
        }

        /// <summary>
        /// 搜索服务
        /// </summary>
        public async Task<List<SystemdServiceInfo>> SearchServicesAsync(string keyword)
        {
            var allServices = await GetServicesAsync();

            if (string.IsNullOrWhiteSpace(keyword))
            {
                return allServices;
            }

            return allServices.Where(s =>
                s.Name.Contains(keyword, StringComparison.OrdinalIgnoreCase) ||
                s.Description.Contains(keyword, StringComparison.OrdinalIgnoreCase)
            ).ToList();
        }

        /// <summary>
        /// 获取服务详情
        /// </summary>
        public async Task<SystemdServiceInfo?> GetServiceDetailsAsync(string serviceName)
        {
            try
            {
                var services = await GetServicesAsync();
                var service = services.FirstOrDefault(s => s.Name == serviceName);

                if (service != null)
                {
                    // 获取更详细的服务信息
                    var statusResult = await GetServiceStatusAsync(serviceName);
                    if (statusResult.Success)
                    {
                        // 可以在这里解析更详细的状态信息
                        _logger.LogDebug("获取服务详情成功: {ServiceName}", serviceName);
                    }
                }

                return service;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "获取服务详情时出错: {ServiceName}", serviceName);
                return null;
            }
        }

        #region Private Methods

        private List<SystemdServiceInfo> ParseServiceList(string output)
        {
            var services = new List<SystemdServiceInfo>();
            var lines = output.Split('\n', StringSplitOptions.RemoveEmptyEntries);

            foreach (var line in lines)
            {
                var match = ServiceListRegex().Match(line);
                if (match.Success)
                {
                    var serviceName = match.Groups["name"].Value;
                    var service = new SystemdServiceInfo
                    {
                        Name = serviceName,
                        Status = match.Groups["sub"].Value,
                        IsActive = match.Groups["active"].Value == "active",
                        Description = match.Groups["description"].Value.Trim(),
                        UnitFile = $"/etc/systemd/system/{serviceName}" // 设置UnitFile路径
                    };

                    // 解析运行时间和进程ID
                    ParseServiceDetails(service);

                    services.Add(service);
                }
            }

            return services;
        }

        private async Task LoadEnabledStatusAsync(List<SystemdServiceInfo> services)
        {
            foreach (var service in services)
            {
                try
                {
                    var result = await _commandExecutor.ExecuteCommandAsync("systemctl", $"is-enabled {service.Name}");
                    var output = result.Output?.Trim();

                    // 检查是否启用自启动
                    service.IsEnabled = result.Success && output == "enabled";

                    _logger.LogDebug("服务 {ServiceName} 启用状态: {IsEnabled} (输出: {Output})",
                        service.Name, service.IsEnabled, output);
                }
                catch (Exception ex)
                {
                    service.IsEnabled = false;
                    _logger.LogWarning(ex, "检查服务启用状态失败 {ServiceName}", service.Name);
                }
            }
        }

        private void MarkCustomServices(List<SystemdServiceInfo> services)
        {
            foreach (var service in services)
            {
                // 简化逻辑：只要服务名以指定前缀开头，就认为是自定义服务
                service.IsCustomService = service.Name.StartsWith(_settings.ServiceNamePrefix);

                _logger.LogDebug("服务 {ServiceName} 标记为自定义服务: {IsCustomService}",
                    service.Name, service.IsCustomService);
            }
        }

        private async Task AddUnloadedCustomServicesAsync(List<SystemdServiceInfo> services)
        {
            try
            {
                if (!Directory.Exists(_settings.ServiceDirectory))
                {
                    return;
                }

                var serviceFiles = Directory.GetFiles(_settings.ServiceDirectory, $"{_settings.ServiceNamePrefix}*.service");
                foreach (var filePath in serviceFiles)
                {
                    var fileName = Path.GetFileNameWithoutExtension(filePath);
                    var serviceName = fileName.Substring(_settings.ServiceNamePrefix.Length); // 移除前缀获取原始服务名

                    // 检查服务是否已经在服务列表中
                    // systemctl返回的服务名带.service后缀，而fileName不带后缀
                    if (!services.Any(s => s.Name == fileName || s.Name == fileName + ".service"))
                    {
                        // 读取服务文件内容
                        var content = await File.ReadAllTextAsync(filePath);
                        var config = ParseServiceConfiguration(content);

                        // 创建服务信息 - 使用带前缀的完整服务名
                        var serviceInfo = new SystemdServiceInfo
                        {
                            Name = fileName, // 使用带前缀的完整服务名
                            Status = "inactive",
                            IsActive = false,
                            Description = config.Unit.Description ?? $"自定义服务: {serviceName}",
                            IsEnabled = false,
                            IsCustomService = true,
                            UnitFile = filePath,
                            Type = config.Service.Type ?? "unknown"
                        };

                        services.Add(serviceInfo);
                        _logger.LogDebug("添加未加载的自定义服务: {ServiceName}", fileName);
                    }
                }
            }
            catch (Exception ex)
            {
                _logger.LogWarning(ex, "添加未加载的自定义服务时出错 from {Directory}", _settings.ServiceDirectory);
            }
        }

        private void ParseServiceDetails(SystemdServiceInfo service)
        {
            try
            {
                // 尝试获取更多服务详情
                // 注意：这里可以进一步解析服务详情，如运行时间、进程ID等
                // 为了性能考虑，暂时使用基本信息
                service.MainPid = null;
                service.RunningTime = null;
                service.Type = "unknown";
            }
            catch (Exception ex)
            {
                _logger.LogWarning(ex, "解析服务详情失败 {ServiceName}", service.Name);
            }
        }

        private Models.ServiceConfiguration ParseServiceConfiguration(string content)
        {
            var config = new Models.ServiceConfiguration();

            // 简单的解析实现，实际项目中可以使用更完善的 INI 解析器
            var lines = content.Split('\n');
            string? currentSection = null;

            foreach (var line in lines)
            {
                var trimmed = line.Trim();

                if (string.IsNullOrEmpty(trimmed) || trimmed.StartsWith("#"))
                    continue;

                if (trimmed.StartsWith("[") && trimmed.EndsWith("]"))
                {
                    currentSection = trimmed.Substring(1, trimmed.Length - 2);
                    continue;
                }

                var parts = trimmed.Split('=', 2);
                if (parts.Length == 2)
                {
                    var key = parts[0].Trim();
                    var value = parts[1].Trim();

                    switch (currentSection?.ToLower())
                    {
                        case "unit":
                            ParseUnitSection(config.Unit, key, value);
                            break;
                        case "service":
                            ParseServiceSection(config.Service, key, value);
                            break;
                        case "install":
                            ParseInstallSection(config.Install, key, value);
                            break;
                    }
                }
            }

            return config;
        }

        private void ParseUnitSection(Models.UnitSection unit, string key, string value)
        {
            switch (key.ToLower())
            {
                case "description":
                    unit.Description = value;
                    break;
                case "after":
                    unit.After = value.Split(' ', StringSplitOptions.RemoveEmptyEntries);
                    break;
                case "requires":
                    unit.Requires = value.Split(' ', StringSplitOptions.RemoveEmptyEntries);
                    break;
                case "wants":
                    unit.Wants = value.Split(' ', StringSplitOptions.RemoveEmptyEntries);
                    break;
            }
        }

        private void ParseServiceSection(Models.ServiceSection service, string key, string value)
        {
            switch (key.ToLower())
            {
                case "type":
                    service.Type = value;
                    break;
                case "user":
                    service.User = value;
                    break;
                case "group":
                    service.Group = value;
                    break;
                case "workingdirectory":
                    service.WorkingDirectory = value;
                    break;
                case "execstart":
                    service.ExecStart = value;
                    break;
                case "execstop":
                    service.ExecStop = value;
                    break;
                case "restart":
                    service.Restart = value;
                    break;
                case "restartsec":
                    service.RestartSec = value;
                    break;
                case "environment":
                    service.Environment = service.Environment?.Append(value).ToArray() ?? new[] { value };
                    break;
            }
        }

        private void ParseInstallSection(Models.InstallSection install, string key, string value)
        {
            switch (key.ToLower())
            {
                case "wantedby":
                    install.WantedBy = value.Split(' ', StringSplitOptions.RemoveEmptyEntries);
                    break;
                case "requiredby":
                    install.RequiredBy = value.Split(' ', StringSplitOptions.RemoveEmptyEntries);
                    break;
                case "also":
                    install.Also = value.Split(' ', StringSplitOptions.RemoveEmptyEntries);
                    break;
            }
        }

        #endregion

        #region Regex Patterns

        [GeneratedRegex(@"^\s*(?<name>[^\s]+)\s+(?<loaded>\w+)\s+(?<active>\w+)\s+(?<sub>\w+)\s+(?<description>.+)$")]
        private static partial Regex ServiceListRegex();

        #endregion
    }
}