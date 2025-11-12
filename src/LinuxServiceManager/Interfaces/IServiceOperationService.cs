using LinuxServiceManager.Models;

namespace LinuxServiceManager.Interfaces
{
    /// <summary>
    /// 服务操作服务接口
    /// </summary>
    public interface IServiceOperationService
    {
        /// <summary>
        /// 启动服务
        /// </summary>
        /// <param name="serviceName">服务名称</param>
        /// <returns>操作结果</returns>
        Task<ServiceOperationResult> StartServiceAsync(string serviceName);

        /// <summary>
        /// 停止服务
        /// </summary>
        /// <param name="serviceName">服务名称</param>
        /// <returns>操作结果</returns>
        Task<ServiceOperationResult> StopServiceAsync(string serviceName);

        /// <summary>
        /// 重启服务
        /// </summary>
        /// <param name="serviceName">服务名称</param>
        /// <returns>操作结果</returns>
        Task<ServiceOperationResult> RestartServiceAsync(string serviceName);

        /// <summary>
        /// 启用服务自启动
        /// </summary>
        /// <param name="serviceName">服务名称</param>
        /// <returns>操作结果</returns>
        Task<ServiceOperationResult> EnableServiceAsync(string serviceName);

        /// <summary>
        /// 禁用服务自启动
        /// </summary>
        /// <param name="serviceName">服务名称</param>
        /// <returns>操作结果</returns>
        Task<ServiceOperationResult> DisableServiceAsync(string serviceName);
    }
}