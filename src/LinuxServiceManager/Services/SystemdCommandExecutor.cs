using LinuxServiceManager.Configuration;
using LinuxServiceManager.Interfaces;
using LinuxServiceManager.Models;
using Microsoft.Extensions.Options;
using System.Diagnostics;
using System.Text;
using System.Text.RegularExpressions;

namespace LinuxServiceManager.Services
{
    /// <summary>
    /// Systemd 命令执行器
    /// </summary>
    public partial class SystemdCommandExecutor : ISystemdCommandExecutor
    {
        private readonly ILogger<SystemdCommandExecutor> _logger;
        private readonly SystemdServiceSettings _settings;
        private const string SudoPrefix = "sudo";

        public SystemdCommandExecutor(ILogger<SystemdCommandExecutor> logger, IOptions<SystemdServiceSettings> settings)
        {
            _logger = logger;
            _settings = settings.Value;
        }

        /// <summary>
        /// 执行系统命令
        /// </summary>
        public async Task<Models.CommandResult> ExecuteCommandAsync(string command, string arguments, bool useSudo = false)
        {
            try
            {
                var actualCommand = useSudo ? $"{SudoPrefix} {command}" : command;
                var actualArguments = useSudo ? arguments : arguments;
                var fullArguments = $"{actualCommand} {actualArguments}";

                _logger.LogDebug($"执行系统命令：{fullArguments}");

                var startInfo = new ProcessStartInfo
                {
                    FileName = "/bin/bash",
                    Arguments = $"-c \"{fullArguments}\"",
                    RedirectStandardOutput = true,
                    RedirectStandardError = true,
                    UseShellExecute = false,
                    CreateNoWindow = true,
                    StandardOutputEncoding = Encoding.UTF8,
                    StandardErrorEncoding = Encoding.UTF8
                };

                using var process = Process.Start(startInfo);
                if (process == null)
                {
                    return new Models.CommandResult
                    {
                        Success = false,
                        ErrorMessage = "Failed to start process"
                    };
                }

                var output = await process.StandardOutput.ReadToEndAsync();
                var error = await process.StandardError.ReadToEndAsync();

                await process.WaitForExitAsync();

                return new Models.CommandResult
                {
                    Success = process.ExitCode == 0,
                    ExitCode = process.ExitCode,
                    Output = output,
                    ErrorMessage = error
                };
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "执行命令时出错: {Command} {Arguments}", command, arguments);
                return new Models.CommandResult
                {
                    Success = false,
                    ErrorMessage = ex.Message
                };
            }
        }

        /// <summary>
        /// 执行服务操作命令
        /// </summary>
        public async Task<ServiceOperationResult> ExecuteServiceCommandAsync(string serviceName, string operation)
        {
            _logger.LogInformation("对服务 {ServiceName} 执行 {Operation} 命令", serviceName, operation);

            try
            {
                var safeServiceName = ValidateServiceName(serviceName);
                _logger.LogDebug("验证服务名: {Original} -> {Validated}", serviceName, safeServiceName);

                var fullCommand = $"{operation} {safeServiceName}";
                _logger.LogInformation($"执行命令: systemctl {fullCommand}");

                var result = await ExecuteCommandAsync("systemctl", fullCommand);

                _logger.LogInformation("命令执行结果 {Operation} 在服务 {ServiceName}: 成功={Success}, 退出码={ExitCode}",
                    operation, serviceName, result.Success, result.ExitCode);

                if (!result.Success)
                {
                    _logger.LogWarning("命令执行失败 {Operation} 在服务 {ServiceName}: {Error}",
                        operation, serviceName, result.ErrorMessage);
                }

                // 将操作类型映射到 ServiceOperationType
                var operationType = operation.ToLower() switch
                {
                    "start" => ServiceOperationType.Start,
                    "stop" => ServiceOperationType.Stop,
                    "restart" => ServiceOperationType.Restart,
                    "enable" => ServiceOperationType.Enable,
                    "disable" => ServiceOperationType.Disable,
                    "status" => ServiceOperationType.Status,
                    _ => ServiceOperationType.Status
                };

                return new ServiceOperationResult
                {
                    Success = result.Success,
                    Message = result.Success ? $"服务{operation}操作成功" : $"服务{operation}操作失败",
                    ErrorMessage = result.ErrorMessage,
                    OperationType = operationType,
                    ServiceName = serviceName,
                    Output = result.Output,
                    ExitCode = result.ExitCode
                };
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "执行命令时出错 {Operation} 在服务 {ServiceName}", operation, serviceName);
                return new ServiceOperationResult
                {
                    Success = false,
                    Message = $"服务{operation}操作失败",
                    ErrorMessage = ex.Message,
                    OperationType = ServiceOperationType.Status,
                    ServiceName = serviceName
                };
            }
        }

        /// <summary>
        /// 重载 systemd 守护进程
        /// </summary>
        public async Task<ServiceOperationResult> ReloadDaemonAsync()
        {
            var result = await ExecuteCommandAsync("systemctl", "daemon-reload", useSudo: true);

            return new ServiceOperationResult
            {
                Success = result.Success,
                Message = result.Success ? "daemon-reload 成功" : "daemon-reload 失败",
                ErrorMessage = result.ErrorMessage,
                OperationType = ServiceOperationType.Reload,
                Output = result.Output,
                ExitCode = result.ExitCode
            };
        }

        #region Private Methods

        /// <summary>
        /// 验证服务名称
        /// </summary>
        private string ValidateServiceName(string serviceName)
        {
            // 移除危险字符，只保留字母、数字、连字符和下划线
            return InvalidServiceNameChars().Replace(serviceName, "");
        }

        #endregion

        #region Regex Patterns

        [GeneratedRegex(@"[^a-zA-Z0-9_\-\.]")]
        private static partial Regex InvalidServiceNameChars();

        #endregion
    }
}