using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Moq;
using LinuxServiceManager.Configuration;
using LinuxServiceManager.Interfaces;
using LinuxServiceManager.Models;

namespace LinuxServiceManager.UnitTests.Infrastructure
{
    /// <summary>
    /// Mock对象工厂
    /// </summary>
    public static class MockFactory
    {
        /// <summary>
        /// 创建默认的SystemdServiceSettings配置
        /// </summary>
        public static Mock<IOptions<SystemdServiceSettings>> CreateSystemdServiceSettings(
            string serviceDirectory = "/etc/systemd/system",
            string serviceNamePrefix = "lsm-")
        {
            var mock = new Mock<IOptions<SystemdServiceSettings>>();
            var settings = new SystemdServiceSettings
            {
                ServiceDirectory = serviceDirectory,
                ServiceNamePrefix = serviceNamePrefix
            };
            mock.Setup(x => x.Value).Returns(settings);
            return mock;
        }

        /// <summary>
        /// 创建ILogger Mock
        /// </summary>
        public static Mock<ILogger<T>> CreateLogger<T>()
        {
            return new Mock<ILogger<T>>();
        }

        /// <summary>
        /// 创建ISystemdCommandExecutor Mock
        /// </summary>
        public static Mock<ISystemdCommandExecutor> CreateCommandExecutor()
        {
            return new Mock<ISystemdCommandExecutor>();
        }

        /// <summary>
        /// 创建预配置的命令执行器，返回成功的命令结果
        /// </summary>
        public static Mock<ISystemdCommandExecutor> CreateSuccessCommandExecutor(string output = "")
        {
            var mock = CreateCommandExecutor();
            mock.Setup(x => x.ExecuteCommandAsync(It.IsAny<string>(), It.IsAny<string>(), It.IsAny<bool>()))
                .ReturnsAsync(new CommandResult { Success = true, Output = output, ErrorMessage = string.Empty });
            return mock;
        }

        /// <summary>
        /// 创建预配置的命令执行器，返回失败的命令结果
        /// </summary>
        public static Mock<ISystemdCommandExecutor> CreateFailedCommandExecutor(string errorMessage = "Command failed")
        {
            var mock = CreateCommandExecutor();
            mock.Setup(x => x.ExecuteCommandAsync(It.IsAny<string>(), It.IsAny<string>(), It.IsAny<bool>()))
                .ReturnsAsync(new CommandResult { Success = false, Output = string.Empty, ErrorMessage = errorMessage });
            return mock;
        }

        /// <summary>
        /// 创建服务查询命令的预配置Mock
        /// </summary>
        public static Mock<ISystemdCommandExecutor> CreateServiceQueryCommandExecutor(
            string serviceListOutput = null,
            string serviceStatusOutput = null)
        {
            var mock = CreateCommandExecutor();

            // 默认的服务列表输出
            serviceListOutput ??= TestDataConstants.ServiceListOutput;

            // 默认的服务状态输出
            serviceStatusOutput ??= TestDataConstants.ServiceStatusOutput;

            // 设置服务列表查询
            mock.Setup(x => x.ExecuteCommandAsync("systemctl", It.Is<string>(s => s.Contains("list-units")), true))
                .ReturnsAsync(new CommandResult { Success = true, Output = serviceListOutput, ErrorMessage = string.Empty });

            // 设置服务状态查询
            mock.Setup(x => x.ExecuteCommandAsync("systemctl", It.Is<string>(s => s.Contains("show")), true))
                .ReturnsAsync(new CommandResult { Success = true, Output = serviceStatusOutput, ErrorMessage = string.Empty });

            return mock;
        }

        /// <summary>
        /// 创建服务操作命令的预配置Mock
        /// </summary>
        public static Mock<ISystemdCommandExecutor> CreateServiceOperationCommandExecutor(
            bool success = true,
            string output = "")
        {
            var mock = CreateCommandExecutor();

            // 设置服务操作命令（start, stop, restart, enable, disable）
            mock.Setup(x => x.ExecuteCommandAsync("systemctl", It.Is<string>(s =>
                s.Contains("start") || s.Contains("stop") || s.Contains("restart") ||
                s.Contains("enable") || s.Contains("disable")), true))
                .ReturnsAsync(new CommandResult { Success = success, Output = output, ErrorMessage = string.Empty });

            return mock;
        }
    }
}