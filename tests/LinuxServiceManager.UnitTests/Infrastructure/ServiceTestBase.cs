using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Moq;
using LinuxServiceManager.Configuration;
using LinuxServiceManager.Interfaces;
using LinuxServiceManager.Models;

namespace LinuxServiceManager.UnitTests.Infrastructure
{
    /// <summary>
    /// 服务测试基类，提供常用的Mock对象和配置
    /// </summary>
    public abstract class ServiceTestBase
    {
        protected readonly Mock<ILogger> LoggerMock;
        protected readonly Mock<IOptions<SystemdServiceSettings>> SettingsMock;
        protected readonly Mock<ISystemdCommandExecutor> CommandExecutorMock;

        protected ServiceTestBase()
        {
            LoggerMock = new Mock<ILogger>();
            SettingsMock = new Mock<IOptions<SystemdServiceSettings>>();
            CommandExecutorMock = new Mock<ISystemdCommandExecutor>();

            // 默认配置 - 使用临时目录避免文件系统依赖
            var defaultSettings = new SystemdServiceSettings
            {
                ServiceDirectory = "/tmp/test-services",
                ServiceNamePrefix = "lsm-"
            };
            SettingsMock.Setup(x => x.Value).Returns(defaultSettings);
        }

        /// <summary>
        /// 创建成功的命令执行结果
        /// </summary>
        protected CommandResult CreateSuccessCommandResult(string output = "")
        {
            return new CommandResult
            {
                Success = true,
                Output = output,
                ErrorMessage = string.Empty
            };
        }

        /// <summary>
        /// 创建失败的命令执行结果
        /// </summary>
        protected CommandResult CreateFailedCommandResult(string errorMessage = "Command failed")
        {
            return new CommandResult
            {
                Success = false,
                Output = string.Empty,
                ErrorMessage = errorMessage
            };
        }

        /// <summary>
        /// 创建成功的服务操作结果
        /// </summary>
        protected ServiceOperationResult CreateSuccessServiceOperationResult(string message = "Operation completed successfully")
        {
            return new ServiceOperationResult
            {
                Success = true,
                Message = message,
                ErrorMessage = null
            };
        }

        /// <summary>
        /// 创建失败的服务操作结果
        /// </summary>
        protected ServiceOperationResult CreateFailedServiceOperationResult(string errorMessage = "Operation failed")
        {
            return new ServiceOperationResult
            {
                Success = false,
                Message = "Operation failed",
                ErrorMessage = errorMessage
            };
        }

        /// <summary>
        /// 验证日志是否包含特定消息
        /// </summary>
        protected void VerifyLogContains(string expectedMessage, Microsoft.Extensions.Logging.LogLevel logLevel = Microsoft.Extensions.Logging.LogLevel.Information)
        {
            LoggerMock.Verify(
                x => x.Log(
                    logLevel,
                    It.IsAny<EventId>(),
                    It.Is<It.IsAnyType>((v, t) => v.ToString().Contains(expectedMessage)),
                    It.IsAny<Exception>(),
                    It.IsAny<Func<It.IsAnyType, Exception, string>>()),
                Times.AtLeastOnce);
        }

        /// <summary>
        /// 断言服务操作结果成功
        /// </summary>
        protected void AssertServiceOperationSuccess(ServiceOperationResult result, string expectedMessage = null)
        {
            Assert.NotNull(result);
            Assert.True(result.Success);
            Assert.Null(result.ErrorMessage);

            if (expectedMessage != null)
            {
                Assert.Contains(expectedMessage, result.Message);
            }
        }

        /// <summary>
        /// 断言服务操作结果失败
        /// </summary>
        protected void AssertServiceOperationFailure(ServiceOperationResult result, string expectedErrorMessage = null)
        {
            Assert.NotNull(result);
            Assert.False(result.Success);
            Assert.NotNull(result.ErrorMessage);

            if (expectedErrorMessage != null)
            {
                Assert.Contains(expectedErrorMessage, result.ErrorMessage);
            }
        }
    }
}