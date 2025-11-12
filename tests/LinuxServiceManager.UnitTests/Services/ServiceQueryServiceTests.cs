using Xunit;
using Moq;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using LinuxServiceManager.Services;
using LinuxServiceManager.Interfaces;
using LinuxServiceManager.Models;
using LinuxServiceManager.Configuration;
using LinuxServiceManager.UnitTests.Infrastructure;

namespace LinuxServiceManager.UnitTests.Services
{
    public class ServiceQueryServiceTests : ServiceTestBase
    {
        private readonly ServiceQueryService _service;

        public ServiceQueryServiceTests()
        {
            var loggerMock = new Mock<ILogger<ServiceQueryService>>();
            _service = new ServiceQueryService(loggerMock.Object, SettingsMock.Object, CommandExecutorMock.Object);
            Logger = loggerMock;
        }

        private Mock<ILogger<ServiceQueryService>> Logger { get; set; }

        /// <summary>
        /// 验证 ServiceQueryService 的日志是否包含特定消息
        /// </summary>
        private new void VerifyLogContains(string expectedMessage, Microsoft.Extensions.Logging.LogLevel logLevel = Microsoft.Extensions.Logging.LogLevel.Information)
        {
            Logger.Verify(
                x => x.Log(
                    logLevel,
                    It.IsAny<EventId>(),
                    It.Is<It.IsAnyType>((v, t) => v.ToString().Contains(expectedMessage)),
                    It.IsAny<Exception>(),
                    It.IsAny<Func<It.IsAnyType, Exception?, string>>()),
                Times.AtLeastOnce);
        }

        [Fact]
        public void Constructor_ShouldInitializeSuccessfully()
        {
            // Arrange & Act
            var loggerMock = new Mock<ILogger<ServiceQueryService>>();
            var service = new ServiceQueryService(loggerMock.Object, SettingsMock.Object, CommandExecutorMock.Object);

            // Assert
            Assert.NotNull(service);
        }

        [Fact]
        public async Task GetServicesAsync_ShouldReturnEmptyList_WhenCommandFails()
        {
            // Arrange
            CommandExecutorMock
                .Setup(x => x.ExecuteCommandAsync("systemctl", It.IsAny<string>(), false))
                .ReturnsAsync(CreateFailedCommandResult("Command failed"));

            // Act
            var result = await _service.GetServicesAsync();

            // Assert
            Assert.NotNull(result);
            Assert.Empty(result);
            VerifyLogContains("获取服务列表失败", Microsoft.Extensions.Logging.LogLevel.Error);
        }

        [Fact]
        public async Task GetServicesAsync_ShouldReturnServices_WhenCommandSucceeds()
        {
            // Arrange
            var serviceListOutput = "test-service.service                loaded    active   running Test Service\n" +
                                  "lsm-custom.service                   loaded    active   running Custom Service";

            CommandExecutorMock
                .Setup(x => x.ExecuteCommandAsync("systemctl", "list-units --type=service --all --no-pager --no-legend", false))
                .ReturnsAsync(CreateSuccessCommandResult(serviceListOutput));

            // Mock is-enabled commands for each service
            CommandExecutorMock
                .Setup(x => x.ExecuteCommandAsync("systemctl", "is-enabled test-service.service", false))
                .ReturnsAsync(new CommandResult { Success = true, Output = "enabled", ErrorMessage = "" });

            CommandExecutorMock
                .Setup(x => x.ExecuteCommandAsync("systemctl", "is-enabled lsm-custom.service", false))
                .ReturnsAsync(new CommandResult { Success = true, Output = "enabled", ErrorMessage = "" });

            // Act
            var result = await _service.GetServicesAsync();

            // Assert
            Assert.NotNull(result);
            Assert.Equal(2, result.Count);
            Assert.Contains(result, s => s.Name == "test-service.service");
            Assert.Contains(result, s => s.Name == "lsm-custom.service");
        }

        [Fact]
        public async Task GetServicesAsync_ShouldMarkCustomServices()
        {
            // Arrange
            var serviceListOutput = "test-service.service                loaded    active   running Test Service\n" +
                                  "lsm-custom.service                   loaded    active   running Custom Service";

            CommandExecutorMock
                .Setup(x => x.ExecuteCommandAsync("systemctl", "list-units --type=service --all --no-pager --no-legend", false))
                .ReturnsAsync(CreateSuccessCommandResult(serviceListOutput));

            // Mock is-enabled commands for each service
            CommandExecutorMock
                .Setup(x => x.ExecuteCommandAsync("systemctl", "is-enabled test-service.service", false))
                .ReturnsAsync(new CommandResult { Success = true, Output = "enabled", ErrorMessage = "" });

            CommandExecutorMock
                .Setup(x => x.ExecuteCommandAsync("systemctl", "is-enabled lsm-custom.service", false))
                .ReturnsAsync(new CommandResult { Success = true, Output = "enabled", ErrorMessage = "" });

            // Act
            var result = await _service.GetServicesAsync();

            // Assert
            var customService = result.First(s => s.Name == "lsm-custom.service");
            var systemService = result.First(s => s.Name == "test-service.service");

            Assert.True(customService.IsCustomService);
            Assert.False(systemService.IsCustomService);
        }

        [Fact]
        public async Task GetServiceStatusAsync_ShouldReturnStatus_WhenCommandSucceeds()
        {
            // Arrange
            var serviceName = "test-service.service";
            var statusOutput = "ActiveState=active\nSubState=running\nLoadState=loaded";

            CommandExecutorMock
                .Setup(x => x.ExecuteServiceCommandAsync(serviceName, "status"))
                .ReturnsAsync(new ServiceOperationResult
                {
                    Success = true,
                    Output = statusOutput,
                    Message = "服务status操作成功"
                });

            // Act
            var result = await _service.GetServiceStatusAsync(serviceName);

            // Assert
            Assert.NotNull(result);
            Assert.True(result.Success);
            Assert.Equal(statusOutput, result.Output);
        }

        [Fact]
        public async Task GetServiceStatusAsync_ShouldReturnFailure_WhenCommandFails()
        {
            // Arrange
            var serviceName = "test-service.service";

            CommandExecutorMock
                .Setup(x => x.ExecuteServiceCommandAsync(serviceName, "status"))
                .ReturnsAsync(new ServiceOperationResult
                {
                    Success = false,
                    ErrorMessage = "Service not found",
                    Message = "服务status操作失败"
                });

            // Act
            var result = await _service.GetServiceStatusAsync(serviceName);

            // Assert
            Assert.NotNull(result);
            Assert.False(result.Success);
            Assert.Equal("Service not found", result.ErrorMessage);
        }

        [Fact]
        public async Task SearchServicesAsync_ShouldFilterServices()
        {
            // Arrange
            var serviceListOutput = "test-service.service                loaded    active   running Test Service\n" +
                                  "lsm-custom.service                   loaded    active   running Custom Service";

            CommandExecutorMock
                .Setup(x => x.ExecuteCommandAsync("systemctl", "list-units --type=service --all --no-pager --no-legend", false))
                .ReturnsAsync(CreateSuccessCommandResult(serviceListOutput));

            // Mock is-enabled commands for each service
            CommandExecutorMock
                .Setup(x => x.ExecuteCommandAsync("systemctl", "is-enabled test-service.service", false))
                .ReturnsAsync(new CommandResult { Success = true, Output = "enabled", ErrorMessage = "" });

            CommandExecutorMock
                .Setup(x => x.ExecuteCommandAsync("systemctl", "is-enabled lsm-custom.service", false))
                .ReturnsAsync(new CommandResult { Success = true, Output = "enabled", ErrorMessage = "" });

            // Act
            var result = await _service.SearchServicesAsync("custom");

            // Assert
            Assert.Single(result);
            Assert.Equal("lsm-custom.service", result.First().Name);
        }

        [Fact]
        public async Task GetServiceDetailsAsync_ShouldReturnServiceDetails()
        {
            // Arrange
            var serviceName = "test-service.service";
            var serviceListOutput = "test-service.service                loaded    active   running Test Service\n" +
                                  "lsm-custom.service                   loaded    active   running Custom Service";

            CommandExecutorMock
                .Setup(x => x.ExecuteCommandAsync("systemctl", "list-units --type=service --all --no-pager --no-legend", false))
                .ReturnsAsync(CreateSuccessCommandResult(serviceListOutput));

            // Mock is-enabled commands for each service
            CommandExecutorMock
                .Setup(x => x.ExecuteCommandAsync("systemctl", "is-enabled test-service.service", false))
                .ReturnsAsync(new CommandResult { Success = true, Output = "enabled", ErrorMessage = "" });

            CommandExecutorMock
                .Setup(x => x.ExecuteCommandAsync("systemctl", "is-enabled lsm-custom.service", false))
                .ReturnsAsync(new CommandResult { Success = true, Output = "enabled", ErrorMessage = "" });

            // Mock status command for the specific service
            CommandExecutorMock
                .Setup(x => x.ExecuteServiceCommandAsync(serviceName, "status"))
                .ReturnsAsync(new ServiceOperationResult
                {
                    Success = true,
                    Output = "Active: active (running)",
                    Message = "服务status操作成功"
                });

            // Act
            var result = await _service.GetServiceDetailsAsync(serviceName);

            // Assert
            Assert.NotNull(result);
            Assert.Equal("test-service.service", result.Name);
            Assert.Equal("Test Service", result.Description);
        }

        [Fact]
        public async Task GetServiceDetailsAsync_ShouldReturnNull_WhenServiceNotFound()
        {
            // Arrange
            var serviceName = "non-existent.service";
            var serviceListOutput = "test-service.service                loaded    active   running Test Service\n" +
                                  "lsm-custom.service                   loaded    active   running Custom Service";

            CommandExecutorMock
                .Setup(x => x.ExecuteCommandAsync("systemctl", "list-units --type=service --all --no-pager --no-legend", false))
                .ReturnsAsync(CreateSuccessCommandResult(serviceListOutput));

            // Mock is-enabled commands for each service
            CommandExecutorMock
                .Setup(x => x.ExecuteCommandAsync("systemctl", "is-enabled test-service.service", false))
                .ReturnsAsync(new CommandResult { Success = true, Output = "enabled", ErrorMessage = "" });

            CommandExecutorMock
                .Setup(x => x.ExecuteCommandAsync("systemctl", "is-enabled lsm-custom.service", false))
                .ReturnsAsync(new CommandResult { Success = true, Output = "enabled", ErrorMessage = "" });

            // Act
            var result = await _service.GetServiceDetailsAsync(serviceName);

            // Assert
            Assert.Null(result);
        }
    }
}