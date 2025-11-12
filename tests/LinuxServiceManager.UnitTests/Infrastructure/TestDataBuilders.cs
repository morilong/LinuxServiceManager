using LinuxServiceManager.Models;

namespace LinuxServiceManager.UnitTests.Infrastructure
{
    /// <summary>
    /// SystemdServiceInfo 测试数据构建器
    /// </summary>
    public class SystemdServiceInfoBuilder
    {
        private string _name = "test-service.service";
        private string _description = "Test Service";
        private string _status = "active";
        private bool _isEnabled = true;
        private bool _isCustomService = false;

        public SystemdServiceInfoBuilder WithName(string name)
        {
            _name = name;
            return this;
        }

        public SystemdServiceInfoBuilder WithDescription(string description)
        {
            _description = description;
            return this;
        }

        public SystemdServiceInfoBuilder WithStatus(string status)
        {
            _status = status;
            return this;
        }

        public SystemdServiceInfoBuilder WithEnabled(bool isEnabled)
        {
            _isEnabled = isEnabled;
            return this;
        }

        public SystemdServiceInfoBuilder WithCustomService(bool isCustomService)
        {
            _isCustomService = isCustomService;
            return this;
        }

        public SystemdServiceInfo Build()
        {
            return new SystemdServiceInfo
            {
                Name = _name,
                Description = _description,
                Status = _status,
                IsEnabled = _isEnabled,
                IsCustomService = _isCustomService
            };
        }

        /// <summary>
        /// 创建默认的测试服务
        /// </summary>
        public static SystemdServiceInfo CreateDefault()
        {
            return new SystemdServiceInfoBuilder().Build();
        }

        /// <summary>
        /// 创建自定义服务
        /// </summary>
        public static SystemdServiceInfo CreateCustomService(string name = "lsm-custom.service")
        {
            return new SystemdServiceInfoBuilder()
                .WithName(name)
                .WithCustomService(true)
                .Build();
        }

        /// <summary>
        /// 创建系统服务
        /// </summary>
        public static SystemdServiceInfo CreateSystemService(string name = "system-service.service")
        {
            return new SystemdServiceInfoBuilder()
                .WithName(name)
                .WithCustomService(false)
                .Build();
        }
    }

    /// <summary>
    /// ServiceOperationResult 测试数据构建器
    /// </summary>
    public class ServiceOperationResultBuilder
    {
        private bool _success = true;
        private string _message = "Operation completed successfully";
        private string _errorMessage = null;

        public ServiceOperationResultBuilder WithSuccess(bool success)
        {
            _success = success;
            return this;
        }

        public ServiceOperationResultBuilder WithMessage(string message)
        {
            _message = message;
            return this;
        }

        public ServiceOperationResultBuilder WithErrorMessage(string errorMessage)
        {
            _errorMessage = errorMessage;
            return this;
        }

        public ServiceOperationResult Build()
        {
            return new ServiceOperationResult
            {
                Success = _success,
                Message = _message,
                ErrorMessage = _errorMessage ?? string.Empty
            };
        }

        /// <summary>
        /// 创建成功的操作结果
        /// </summary>
        public static ServiceOperationResult CreateSuccess(string message = "Operation completed successfully")
        {
            return new ServiceOperationResultBuilder()
                .WithSuccess(true)
                .WithMessage(message)
                .Build();
        }

        /// <summary>
        /// 创建失败的操作结果
        /// </summary>
        public static ServiceOperationResult CreateFailure(string errorMessage = "Operation failed")
        {
            return new ServiceOperationResultBuilder()
                .WithSuccess(false)
                .WithErrorMessage(errorMessage)
                .Build();
        }
    }

    /// <summary>
    /// CommandResult 测试数据构建器
    /// </summary>
    public class CommandResultBuilder
    {
        private bool _success = true;
        private string _output = "Command executed successfully";
        private string _errorMessage = null;

        public CommandResultBuilder WithSuccess(bool success)
        {
            _success = success;
            return this;
        }

        public CommandResultBuilder WithOutput(string output)
        {
            _output = output;
            return this;
        }

        public CommandResultBuilder WithErrorMessage(string errorMessage)
        {
            _errorMessage = errorMessage;
            return this;
        }

        public CommandResult Build()
        {
            return new CommandResult
            {
                Success = _success,
                Output = _output,
                ErrorMessage = _errorMessage ?? string.Empty
            };
        }

        /// <summary>
        /// 创建成功的命令结果
        /// </summary>
        public static CommandResult CreateSuccess(string output = "Command executed successfully")
        {
            return new CommandResultBuilder()
                .WithSuccess(true)
                .WithOutput(output)
                .Build();
        }

        /// <summary>
        /// 创建失败的命令结果
        /// </summary>
        public static CommandResult CreateFailure(string errorMessage = "Command failed")
        {
            return new CommandResultBuilder()
                .WithSuccess(false)
                .WithErrorMessage(errorMessage)
                .Build();
        }
    }

    /// <summary>
    /// 测试数据常量
    /// </summary>
    public static class TestDataConstants
    {
        // 服务名称
        public const string TestServiceName = "test-service.service";
        public const string CustomServiceName = "lsm-custom.service";
        public const string SystemServiceName = "system-service.service";

        // 服务状态
        public const string ActiveStatus = "active";
        public const string InactiveStatus = "inactive";
        public const string FailedStatus = "failed";

        // 命令输出
        public const string ServiceListOutput = "test-service.service                loaded    active   running Test Service\nlsm-custom.service                   loaded    active   running Custom Service";
        public const string ServiceStatusOutput = "Active: active (running)";

        // 错误消息
        public const string CommandFailedError = "Command execution failed";
        public const string ServiceNotFoundError = "Service not found";
        public const string PermissionDeniedError = "Permission denied";
    }
}