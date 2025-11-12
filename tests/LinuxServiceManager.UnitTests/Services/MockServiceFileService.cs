using LinuxServiceManager.Configuration;
using LinuxServiceManager.Interfaces;
using LinuxServiceManager.Models;
using LinuxServiceManager.Services;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

namespace LinuxServiceManager.UnitTests.Services
{
    /// <summary>
    /// Mock 服务文件服务，用于单元测试
    /// </summary>
    public class MockServiceFileService : ServiceFileService
    {
        private readonly Dictionary<string, string> _mockFiles;

        public MockServiceFileService(
            ILogger<ServiceFileService> logger,
            IOptions<SystemdServiceSettings> settings,
            ISystemdCommandExecutor commandExecutor,
            IServiceConfigurationParser configurationParser)
            : base(logger, settings, commandExecutor, configurationParser)
        {
            _mockFiles = new Dictionary<string, string>();
        }

        protected override bool FileExists(string path)
        {
            return _mockFiles.ContainsKey(path);
        }

        protected override Task WriteFileAsync(string path, string content)
        {
            _mockFiles[path] = content;
            return Task.CompletedTask;
        }

        protected override Task<string> ReadFileAsync(string path)
        {
            if (_mockFiles.TryGetValue(path, out var content))
            {
                return Task.FromResult(content);
            }
            throw new FileNotFoundException("File not found", path);
        }

        protected override void DeleteFile(string path)
        {
            _mockFiles.Remove(path);
        }

        public void AddMockFile(string path, string content)
        {
            _mockFiles[path] = content;
        }

        public bool HasMockFile(string path)
        {
            return _mockFiles.ContainsKey(path);
        }

        public void ClearMockFiles()
        {
            _mockFiles.Clear();
        }
    }
}