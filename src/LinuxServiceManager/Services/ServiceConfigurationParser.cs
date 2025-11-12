using LinuxServiceManager.Interfaces;
using LinuxServiceManager.Models;

namespace LinuxServiceManager.Services
{
    /// <summary>
    /// 服务配置解析器
    /// </summary>
    public class ServiceConfigurationParser : IServiceConfigurationParser
    {
        private readonly ILogger<ServiceConfigurationParser> _logger;

        public ServiceConfigurationParser(ILogger<ServiceConfigurationParser> logger)
        {
            _logger = logger;
        }

        /// <summary>
        /// 解析服务配置文件内容
        /// </summary>
        public Models.ServiceConfiguration ParseServiceConfiguration(string content)
        {
            var config = new Models.ServiceConfiguration();

            try
            {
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

                _logger.LogDebug("成功解析服务配置，Unit节: {UnitCount}, Service节: {ServiceCount}, Install节: {InstallCount}",
                    config.Unit.GetType().GetProperties().Length,
                    config.Service.GetType().GetProperties().Length,
                    config.Install.GetType().GetProperties().Length);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "解析服务配置时出错");
            }

            return config;
        }

        /// <summary>
        /// 验证服务配置文件语法
        /// </summary>
        public bool ValidateServiceFileSyntax(string content)
        {
            try
            {
                // 基本语法验证
                if (string.IsNullOrWhiteSpace(content))
                    return false;

                // 检查是否包含必要的节
                var lines = content.Split('\n');
                bool hasUnitSection = false;
                bool hasServiceSection = false;

                foreach (var line in lines)
                {
                    var trimmed = line.Trim();
                    if (trimmed == "[Unit]")
                        hasUnitSection = true;
                    else if (trimmed == "[Service]")
                        hasServiceSection = true;
                }

                if (!hasUnitSection || !hasServiceSection)
                {
                    _logger.LogWarning("服务配置文件缺少必要的节: Unit={HasUnit}, Service={HasService}",
                        hasUnitSection, hasServiceSection);
                    return false;
                }

                // 检查 ExecStart 是否存在
                if (!content.Contains("ExecStart="))
                {
                    _logger.LogWarning("服务配置文件缺少 ExecStart 指令");
                    return false;
                }

                return true;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "验证服务配置文件语法时出错");
                return false;
            }
        }

        #region Private Methods

        private void ParseUnitSection(UnitSection unit, string key, string value)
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

        private void ParseServiceSection(ServiceSection service, string key, string value)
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

        private void ParseInstallSection(InstallSection install, string key, string value)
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
    }
}