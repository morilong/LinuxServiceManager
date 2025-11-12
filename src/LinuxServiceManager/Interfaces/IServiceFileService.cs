using LinuxServiceManager.Models;

namespace LinuxServiceManager.Interfaces
{
    /// <summary>
    /// 服务文件管理服务接口
    /// </summary>
    public interface IServiceFileService
    {
        /// <summary>
        /// 创建服务文件
        /// </summary>
        /// <param name="serviceFile">服务文件内容</param>
        /// <returns>操作结果</returns>
        Task<ServiceOperationResult> CreateServiceFileAsync(ServiceFileContent serviceFile);

        /// <summary>
        /// 更新服务文件
        /// </summary>
        /// <param name="serviceFile">服务文件内容</param>
        /// <returns>操作结果</returns>
        Task<ServiceOperationResult> UpdateServiceFileAsync(ServiceFileContent serviceFile);

        /// <summary>
        /// 删除服务文件
        /// </summary>
        /// <param name="serviceName">服务名称</param>
        /// <returns>操作结果</returns>
        Task<ServiceOperationResult> DeleteServiceFileAsync(string serviceName);

        /// <summary>
        /// 获取服务文件内容
        /// </summary>
        /// <param name="serviceName">服务名称</param>
        /// <returns>服务文件内容</returns>
        Task<ServiceFileContent?> GetServiceFileContentAsync(string serviceName);

        /// <summary>
        /// 验证服务文件内容
        /// </summary>
        /// <param name="content">服务文件内容</param>
        /// <returns>验证结果</returns>
        Task<ServiceOperationResult> ValidateServiceFileAsync(string content);
    }
}