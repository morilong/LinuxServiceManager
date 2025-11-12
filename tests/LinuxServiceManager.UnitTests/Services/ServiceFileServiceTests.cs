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
    public class ServiceFileServiceTests : ServiceTestBase
    {
        private readonly MockServiceFileService _service;
        private readonly Mock<IServiceConfigurationParser> _configurationParserMock;

        public ServiceFileServiceTests()
        {
            var loggerMock = new Mock<ILogger<ServiceFileService>>();
            _configurationParserMock = new Mock<IServiceConfigurationParser>();
            _configurationParserMock.Setup(x => x.ValidateServiceFileSyntax(It.IsAny<string>())).Returns(true);

            _service = new MockServiceFileService(
                loggerMock.Object,
                SettingsMock.Object,
                CommandExecutorMock.Object,
                _configurationParserMock.Object);
        }

        [Fact]
        public void Constructor_ShouldInitializeSuccessfully()
        {
            // Arrange & Act
            var loggerMock = new Mock<ILogger<ServiceFileService>>();
            var configurationParserMock = new Mock<IServiceConfigurationParser>();
            var service = new MockServiceFileService(
                loggerMock.Object,
                SettingsMock.Object,
                CommandExecutorMock.Object,
                configurationParserMock.Object);

            // Assert
            Assert.NotNull(service);
        }

        [Fact]
        public async Task CreateServiceFileAsync_ShouldReturnSuccess_WhenFileCreatedSuccessfully()
        {
            // Arrange
            var serviceName = "lsm-test.service";
            var content = "[Unit]\nDescription=Test Service\n[Service]\nType=simple\nExecStart=/bin/echo test\n[Install]\nWantedBy=multi-user.target";
            var serviceFile = new ServiceFileContent
            {
                ServiceName = serviceName,
                Content = content
            };

            // Mock 文件系统操作 - 文件不存在
            // 注意：MockServiceFileService 会自动处理文件系统操作

            CommandExecutorMock
                .Setup(x => x.ReloadDaemonAsync())
                .ReturnsAsync(CreateSuccessServiceOperationResult());

            // Act
            var result = await _service.CreateServiceFileAsync(serviceFile);

            // Assert
            AssertServiceOperationSuccess(result, "服务文件创建成功");
        }

        [Fact]
        public async Task CreateServiceFileAsync_ShouldReturnFailure_WhenDaemonReloadFails()
        {
            // Arrange
            var serviceName = "lsm-test-different.service"; // 使用不同的服务名避免冲突
            var content = "[Unit]\nDescription=Test Service\n[Service]\nType=simple\nExecStart=/bin/echo test\n[Install]\nWantedBy=multi-user.target";
            var serviceFile = new ServiceFileContent
            {
                ServiceName = serviceName,
                Content = content
            };

            CommandExecutorMock
                .Setup(x => x.ReloadDaemonAsync())
                .ReturnsAsync(new ServiceOperationResult
                {
                    Success = false,
                    Message = "daemon-reload 失败",
                    ErrorMessage = "Failed to reload daemon"
                });

            // Act
            var result = await _service.CreateServiceFileAsync(serviceFile);

            // Assert
            Assert.NotNull(result);
            Assert.False(result.Success, "Result should indicate failure");
            Assert.Contains("daemon-reload 失败", result.Message);
        }

        [Fact]
        public async Task UpdateServiceFileAsync_ShouldReturnSuccess_WhenFileUpdatedSuccessfully()
        {
            // Arrange
            var serviceName = "lsm-test.service";
            var content = "[Unit]\nDescription=Updated Test Service\n[Service]\nType=simple\nExecStart=/bin/echo updated\n[Install]\nWantedBy=multi-user.target";
            var serviceFile = new ServiceFileContent
            {
                ServiceName = serviceName,
                Content = content
            };

            // 先创建文件，然后更新
            var filePath = "/tmp/test-services/lsm-test.service";
            _service.AddMockFile(filePath, "[Unit]\nDescription=Old Service\n[Service]\nType=simple\nExecStart=/bin/echo old");

            CommandExecutorMock
                .Setup(x => x.ReloadDaemonAsync())
                .ReturnsAsync(CreateSuccessServiceOperationResult());

            // Act
            var result = await _service.UpdateServiceFileAsync(serviceFile);

            // Assert
            AssertServiceOperationSuccess(result, "服务文件更新成功");
        }

        [Fact]
        public async Task UpdateServiceFileAsync_ShouldReturnFailure_WhenDaemonReloadFails()
        {
            // Arrange
            var serviceName = "lsm-test-updated.service";
            var content = "[Unit]\nDescription=Updated Test Service\n[Service]\nType=simple\nExecStart=/bin/echo updated\n[Install]\nWantedBy=multi-user.target";
            var serviceFile = new ServiceFileContent
            {
                ServiceName = serviceName,
                Content = content
            };

            // 先创建文件，然后更新
            var filePath = "/tmp/test-services/lsm-test-updated.service";
            _service.AddMockFile(filePath, "[Unit]\nDescription=Old Service\n[Service]\nType=simple\nExecStart=/bin/echo old");

            CommandExecutorMock
                .Setup(x => x.ReloadDaemonAsync())
                .ReturnsAsync(new ServiceOperationResult
                {
                    Success = false,
                    Message = "daemon-reload 失败",
                    ErrorMessage = "Failed to reload daemon"
                });

            // Act
            var result = await _service.UpdateServiceFileAsync(serviceFile);

            // Assert
            Assert.NotNull(result);
            Assert.False(result.Success);
            Assert.Contains("daemon-reload 失败", result.Message);
        }

        [Fact]
        public async Task DeleteServiceFileAsync_ShouldReturnSuccess_WhenFileDeletedSuccessfully()
        {
            // Arrange
            var serviceName = "lsm-test.service";
            var filePath = "/tmp/test-services/lsm-test.service";

            // 添加 Mock 文件
            _service.AddMockFile(filePath, "[Unit]\nDescription=Test Service\n[Service]\nType=simple\nExecStart=/bin/echo test");

            // 设置停用和停止服务的 Mock
            CommandExecutorMock
                .Setup(x => x.ExecuteServiceCommandAsync(It.IsAny<string>(), "disable"))
                .ReturnsAsync(CreateSuccessServiceOperationResult());
            CommandExecutorMock
                .Setup(x => x.ExecuteServiceCommandAsync(It.IsAny<string>(), "stop"))
                .ReturnsAsync(CreateSuccessServiceOperationResult());
            CommandExecutorMock
                .Setup(x => x.ReloadDaemonAsync())
                .ReturnsAsync(CreateSuccessServiceOperationResult());

            // Act
            var result = await _service.DeleteServiceFileAsync(serviceName);

            // Assert
            AssertServiceOperationSuccess(result, "服务文件删除成功");
        }

        [Fact]
        public async Task DeleteServiceFileAsync_ShouldReturnFailure_WhenDaemonReloadFails()
        {
            // Arrange
            var serviceName = "lsm-test-delete.service";
            var filePath = "/tmp/test-services/lsm-test-delete.service";

            // 添加 Mock 文件
            _service.AddMockFile(filePath, "[Unit]\nDescription=Test Service\n[Service]\nType=simple\nExecStart=/bin/echo test");

            // 设置停用和停止服务的 Mock
            CommandExecutorMock
                .Setup(x => x.ExecuteServiceCommandAsync("lsm-test-delete.service", "disable"))
                .ReturnsAsync(CreateSuccessServiceOperationResult());
            CommandExecutorMock
                .Setup(x => x.ExecuteServiceCommandAsync("lsm-test-delete.service", "stop"))
                .ReturnsAsync(CreateSuccessServiceOperationResult());
            CommandExecutorMock
                .Setup(x => x.ReloadDaemonAsync())
                .ReturnsAsync(new ServiceOperationResult
                {
                    Success = false,
                    Message = "daemon-reload 失败",
                    ErrorMessage = "Failed to reload daemon"
                });

            // Act
            var result = await _service.DeleteServiceFileAsync(serviceName);

            // Assert
            Assert.NotNull(result);
            Assert.False(result.Success);
            Assert.Contains("daemon-reload 失败", result.Message);
        }

        [Fact]
        public async Task GetServiceFileContentAsync_ShouldReturnContent_WhenFileExists()
        {
            // Arrange
            var serviceName = "lsm-test.service";
            var expectedContent = "[Unit]\nDescription=Test Service\n[Service]\nType=simple\nExecStart=/bin/echo test\n[Install]\nWantedBy=multi-user.target";

            // 添加 Mock 文件
            var filePath = "/tmp/test-services/lsm-test.service";
            _service.AddMockFile(filePath, expectedContent);

            // Act
            var result = await _service.GetServiceFileContentAsync(serviceName);

            // Assert
            Assert.NotNull(result);
            Assert.Equal(expectedContent, result.Content);
            Assert.Equal(serviceName, result.ServiceName);
        }

        [Fact]
        public async Task GetServiceFileContentAsync_ShouldReturnNull_WhenFileDoesNotExist()
        {
            // Arrange
            var serviceName = "non-existent-service.service";

            // Act
            var result = await _service.GetServiceFileContentAsync(serviceName);

            // Assert
            Assert.Null(result);
        }

        [Fact]
        public async Task ValidateServiceFileAsync_ShouldReturnSuccess_WhenContentIsValid()
        {
            // Arrange
            var content = "[Unit]\nDescription=Test Service\n[Service]\nType=simple\nExecStart=/bin/echo test\n[Install]\nWantedBy=multi-user.target";

            // Act
            var result = await _service.ValidateServiceFileAsync(content);

            // Assert
            AssertServiceOperationSuccess(result, "服务文件语法有效");
        }

        [Fact]
        public async Task ValidateServiceFileAsync_ShouldReturnFailure_WhenContentIsInvalid()
        {
            // Arrange
            var content = "Invalid service file content";
            _configurationParserMock.Setup(x => x.ValidateServiceFileSyntax(content)).Returns(false);

            // Act
            var result = await _service.ValidateServiceFileAsync(content);

            // Assert
            Assert.NotNull(result);
            Assert.False(result.Success);
            Assert.Equal("服务文件语法无效", result.Message);
        }
    }
}