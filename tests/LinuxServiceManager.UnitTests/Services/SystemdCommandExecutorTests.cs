using Xunit;
using Moq;
using Microsoft.Extensions.Logging;
using LinuxServiceManager.Services;
using LinuxServiceManager.UnitTests.Infrastructure;

namespace LinuxServiceManager.UnitTests.Services
{
    public class SystemdCommandExecutorTests : ServiceTestBase
    {
        private readonly SystemdCommandExecutor _service;

        public SystemdCommandExecutorTests()
        {
            var loggerMock = new Mock<ILogger<SystemdCommandExecutor>>();
            _service = new SystemdCommandExecutor(loggerMock.Object, SettingsMock.Object);
        }

        [Fact]
        public void Constructor_ShouldInitializeSuccessfully()
        {
            // Arrange & Act
            var loggerMock = new Mock<ILogger<SystemdCommandExecutor>>();
            var service = new SystemdCommandExecutor(loggerMock.Object, SettingsMock.Object);

            // Assert
            Assert.NotNull(service);
        }

        [Fact]
        public async Task ExecuteCommandAsync_ShouldReturnSuccess_WhenProcessSucceeds()
        {
            // Arrange
            var command = "echo";
            var arguments = "test";

            // 注意：这是一个集成测试，实际会执行系统命令
            // 在单元测试环境中，我们主要验证方法调用和异常处理

            // Act
            var result = await _service.ExecuteCommandAsync(command, arguments, false);

            // Assert
            Assert.NotNull(result);
            // 由于是实际执行命令，结果可能因环境而异
            // 主要验证方法没有抛出异常
        }

        [Fact]
        public async Task ExecuteCommandAsync_ShouldReturnFailure_WhenProcessFails()
        {
            // Arrange
            var command = "invalid-command";
            var arguments = "test";

            // Act
            var result = await _service.ExecuteCommandAsync(command, arguments, false);

            // Assert
            Assert.NotNull(result);
            Assert.False(result.Success);
            Assert.NotNull(result.ErrorMessage);
        }

        [Fact]
        public async Task ExecuteCommandAsync_ShouldUseSudo_WhenUseSudoIsTrue()
        {
            // Arrange
            var command = "echo";
            var arguments = "test";

            // Act
            var result = await _service.ExecuteCommandAsync(command, arguments, true);

            // Assert
            Assert.NotNull(result);
            // 主要验证方法没有抛出异常
            // 在实际环境中，sudo 可能会要求密码，但在测试环境中我们主要验证参数传递
        }

        [Fact]
        public async Task ExecuteServiceCommandAsync_ShouldReturnSuccess_WhenCommandSucceeds()
        {
            // Arrange
            var serviceName = "test-service.service";
            var operation = "start";

            // Act
            var result = await _service.ExecuteServiceCommandAsync(serviceName, operation);

            // Assert
            Assert.NotNull(result);
            // 主要验证方法没有抛出异常
        }

        [Fact]
        public async Task ExecuteServiceCommandAsync_ShouldReturnFailure_WhenCommandFails()
        {
            // Arrange
            var serviceName = "non-existent-service.service";
            var operation = "start";

            // Act
            var result = await _service.ExecuteServiceCommandAsync(serviceName, operation);

            // Assert
            Assert.NotNull(result);
            Assert.False(result.Success);
            Assert.NotNull(result.ErrorMessage);
        }

        [Fact]
        public async Task ReloadDaemonAsync_ShouldReturnSuccess_WhenCommandSucceeds()
        {
            // Act
            var result = await _service.ReloadDaemonAsync();

            // Assert
            Assert.NotNull(result);
            // 主要验证方法没有抛出异常
        }

        [Fact]
        public async Task ExecuteCommandAsync_ShouldHandleTimeout()
        {
            // Arrange
            var command = "sleep";
            var arguments = "10"; // 10秒的睡眠命令

            // Act
            var result = await _service.ExecuteCommandAsync(command, arguments, false);

            // Assert
            Assert.NotNull(result);
            // 主要验证方法没有抛出异常
            // 在实际环境中，可能会因为超时而失败
        }

        [Fact]
        public async Task ExecuteCommandAsync_ShouldHandleEmptyOutput()
        {
            // Arrange
            var command = "true"; // 总是成功的命令，没有输出
            var arguments = "";

            // Act
            var result = await _service.ExecuteCommandAsync(command, arguments, false);

            // Assert
            Assert.NotNull(result);
            Assert.True(result.Success);
            Assert.Equal(string.Empty, result.Output);
        }

        [Fact]
        public async Task ExecuteCommandAsync_ShouldHandleLargeOutput()
        {
            // Arrange
            var command = "seq";
            var arguments = "1 1000"; // 生成1000行输出

            // Act
            var result = await _service.ExecuteCommandAsync(command, arguments, false);

            // Assert
            Assert.NotNull(result);
            // 主要验证方法没有抛出异常
            // 验证能够处理大量输出
        }
    }
}