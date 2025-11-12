using LinuxServiceManager.Configuration;
using LinuxServiceManager.Interfaces;
using LinuxServiceManager.Models;
using Microsoft.Extensions.Options;

namespace LinuxServiceManager.Services
{
    /// <summary>
    /// 服务操作服务
    /// </summary>
    public class ServiceOperationService : IServiceOperationService
    {
        private readonly ILogger<ServiceOperationService> _logger;
        private readonly ISystemdCommandExecutor _commandExecutor;

        public ServiceOperationService(
            ILogger<ServiceOperationService> logger,
            ISystemdCommandExecutor commandExecutor)
        {
            _logger = logger;
            _commandExecutor = commandExecutor;
        }

        /// <summary>
        /// 启动服务
        /// </summary>
        public async Task<ServiceOperationResult> StartServiceAsync(string serviceName)
        {
            _logger.LogInformation("启动服务: {ServiceName}", serviceName);
            return await _commandExecutor.ExecuteServiceCommandAsync(serviceName, "start");
        }

        /// <summary>
        /// 停止服务
        /// </summary>
        public async Task<ServiceOperationResult> StopServiceAsync(string serviceName)
        {
            _logger.LogInformation("停止服务: {ServiceName}", serviceName);
            return await _commandExecutor.ExecuteServiceCommandAsync(serviceName, "stop");
        }

        /// <summary>
        /// 重启服务
        /// </summary>
        public async Task<ServiceOperationResult> RestartServiceAsync(string serviceName)
        {
            _logger.LogInformation("重启服务: {ServiceName}", serviceName);
            return await _commandExecutor.ExecuteServiceCommandAsync(serviceName, "restart");
        }

        /// <summary>
        /// 启用服务自启动
        /// </summary>
        public async Task<ServiceOperationResult> EnableServiceAsync(string serviceName)
        {
            _logger.LogInformation("启用服务自启动: {ServiceName}", serviceName);
            return await _commandExecutor.ExecuteServiceCommandAsync(serviceName, "enable");
        }

        /// <summary>
        /// 禁用服务自启动
        /// </summary>
        public async Task<ServiceOperationResult> DisableServiceAsync(string serviceName)
        {
            _logger.LogInformation("禁用服务自启动: {ServiceName}", serviceName);
            return await _commandExecutor.ExecuteServiceCommandAsync(serviceName, "disable");
        }
    }
}