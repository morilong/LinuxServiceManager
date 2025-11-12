using LinuxServiceManager.Models;

namespace LinuxServiceManager.Interfaces
{
    /// <summary>
    /// 服务查询服务接口
    /// </summary>
    public interface IServiceQueryService
    {
        /// <summary>
        /// 获取所有服务列表
        /// </summary>
        /// <returns>服务信息列表</returns>
        Task<List<SystemdServiceInfo>> GetServicesAsync();

        /// <summary>
        /// 获取服务状态
        /// </summary>
        /// <param name="serviceName">服务名称</param>
        /// <returns>服务操作结果</returns>
        Task<ServiceOperationResult> GetServiceStatusAsync(string serviceName);

        /// <summary>
        /// 搜索服务
        /// </summary>
        /// <param name="keyword">搜索关键词</param>
        /// <returns>匹配的服务列表</returns>
        Task<List<SystemdServiceInfo>> SearchServicesAsync(string keyword);

        /// <summary>
        /// 获取服务详情
        /// </summary>
        /// <param name="serviceName">服务名称</param>
        /// <returns>服务详情信息</returns>
        Task<SystemdServiceInfo?> GetServiceDetailsAsync(string serviceName);
    }
}