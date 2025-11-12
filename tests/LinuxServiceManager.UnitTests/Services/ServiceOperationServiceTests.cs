using Xunit;
using Moq;
using Microsoft.Extensions.Logging;
using LinuxServiceManager.Services;
using LinuxServiceManager.Interfaces;
using LinuxServiceManager.Models;
using LinuxServiceManager.UnitTests.Infrastructure;

namespace LinuxServiceManager.UnitTests.Services
{
    public class ServiceOperationServiceTests : ServiceTestBase
    {
        private readonly ServiceOperationService _service;

        public ServiceOperationServiceTests()
        {
            var loggerMock = new Mock<ILogger<ServiceOperationService>>();
            _service = new ServiceOperationService(
                loggerMock.Object,
                CommandExecutorMock.Object);
        }

        [Fact]
        public void Constructor_ShouldInitializeSuccessfully()
        {
            // Arrange & Act
            var loggerMock = new Mock<ILogger<ServiceOperationService>>();
            var service = new ServiceOperationService(
                loggerMock.Object,
                CommandExecutorMock.Object);

            // Assert
            Assert.NotNull(service);
        }

        [Fact]
        public async Task StartServiceAsync_ShouldReturnSuccess_WhenCommandSucceeds()
        {
            // Arrange
            var serviceName = "test-service.service";
            CommandExecutorMock
                .Setup(x => x.ExecuteServiceCommandAsync(serviceName, "start"))
                .ReturnsAsync(CreateSuccessServiceOperationResult("Service started successfully"));

            // Act
            var result = await _service.StartServiceAsync(serviceName);

            // Assert
            AssertServiceOperationSuccess(result, "Service started successfully");
        }

        [Fact]
        public async Task StartServiceAsync_ShouldReturnFailure_WhenCommandFails()
        {
            // Arrange
            var serviceName = "test-service.service";
            var errorMessage = "Failed to start service";
            CommandExecutorMock
                .Setup(x => x.ExecuteServiceCommandAsync(serviceName, "start"))
                .ReturnsAsync(CreateFailedServiceOperationResult(errorMessage));

            // Act
            var result = await _service.StartServiceAsync(serviceName);

            // Assert
            AssertServiceOperationFailure(result, errorMessage);
        }

        [Fact]
        public async Task StopServiceAsync_ShouldReturnSuccess_WhenCommandSucceeds()
        {
            // Arrange
            var serviceName = "test-service.service";
            CommandExecutorMock
                .Setup(x => x.ExecuteServiceCommandAsync(serviceName, "stop"))
                .ReturnsAsync(CreateSuccessServiceOperationResult("Service stopped successfully"));

            // Act
            var result = await _service.StopServiceAsync(serviceName);

            // Assert
            AssertServiceOperationSuccess(result, "Service stopped successfully");
        }

        [Fact]
        public async Task StopServiceAsync_ShouldReturnFailure_WhenCommandFails()
        {
            // Arrange
            var serviceName = "test-service.service";
            var errorMessage = "Failed to stop service";
            CommandExecutorMock
                .Setup(x => x.ExecuteServiceCommandAsync(serviceName, "stop"))
                .ReturnsAsync(CreateFailedServiceOperationResult(errorMessage));

            // Act
            var result = await _service.StopServiceAsync(serviceName);

            // Assert
            AssertServiceOperationFailure(result, errorMessage);
        }

        [Fact]
        public async Task RestartServiceAsync_ShouldReturnSuccess_WhenCommandSucceeds()
        {
            // Arrange
            var serviceName = "test-service.service";
            CommandExecutorMock
                .Setup(x => x.ExecuteServiceCommandAsync(serviceName, "restart"))
                .ReturnsAsync(CreateSuccessServiceOperationResult("Service restarted successfully"));

            // Act
            var result = await _service.RestartServiceAsync(serviceName);

            // Assert
            AssertServiceOperationSuccess(result, "Service restarted successfully");
        }

        [Fact]
        public async Task RestartServiceAsync_ShouldReturnFailure_WhenCommandFails()
        {
            // Arrange
            var serviceName = "test-service.service";
            var errorMessage = "Failed to restart service";
            CommandExecutorMock
                .Setup(x => x.ExecuteServiceCommandAsync(serviceName, "restart"))
                .ReturnsAsync(CreateFailedServiceOperationResult(errorMessage));

            // Act
            var result = await _service.RestartServiceAsync(serviceName);

            // Assert
            AssertServiceOperationFailure(result, errorMessage);
        }

        [Fact]
        public async Task EnableServiceAsync_ShouldReturnSuccess_WhenCommandSucceeds()
        {
            // Arrange
            var serviceName = "test-service.service";
            CommandExecutorMock
                .Setup(x => x.ExecuteServiceCommandAsync(serviceName, "enable"))
                .ReturnsAsync(CreateSuccessServiceOperationResult("Service enabled successfully"));

            // Act
            var result = await _service.EnableServiceAsync(serviceName);

            // Assert
            AssertServiceOperationSuccess(result, "Service enabled successfully");
        }

        [Fact]
        public async Task EnableServiceAsync_ShouldReturnFailure_WhenCommandFails()
        {
            // Arrange
            var serviceName = "test-service.service";
            var errorMessage = "Failed to enable service";
            CommandExecutorMock
                .Setup(x => x.ExecuteServiceCommandAsync(serviceName, "enable"))
                .ReturnsAsync(CreateFailedServiceOperationResult(errorMessage));

            // Act
            var result = await _service.EnableServiceAsync(serviceName);

            // Assert
            AssertServiceOperationFailure(result, errorMessage);
        }

        [Fact]
        public async Task DisableServiceAsync_ShouldReturnSuccess_WhenCommandSucceeds()
        {
            // Arrange
            var serviceName = "test-service.service";
            CommandExecutorMock
                .Setup(x => x.ExecuteServiceCommandAsync(serviceName, "disable"))
                .ReturnsAsync(CreateSuccessServiceOperationResult("Service disabled successfully"));

            // Act
            var result = await _service.DisableServiceAsync(serviceName);

            // Assert
            AssertServiceOperationSuccess(result, "Service disabled successfully");
        }

        [Fact]
        public async Task DisableServiceAsync_ShouldReturnFailure_WhenCommandFails()
        {
            // Arrange
            var serviceName = "test-service.service";
            var errorMessage = "Failed to disable service";
            CommandExecutorMock
                .Setup(x => x.ExecuteServiceCommandAsync(serviceName, "disable"))
                .ReturnsAsync(CreateFailedServiceOperationResult(errorMessage));

            // Act
            var result = await _service.DisableServiceAsync(serviceName);

            // Assert
            AssertServiceOperationFailure(result, errorMessage);
        }

    }
}