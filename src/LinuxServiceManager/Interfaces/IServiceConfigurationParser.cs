namespace LinuxServiceManager.Interfaces
{
    /// <summary>
    /// 服务配置解析器接口
    /// </summary>
    public interface IServiceConfigurationParser
    {
        /// <summary>
        /// 解析服务配置文件内容
        /// </summary>
        /// <param name="content">配置文件内容</param>
        /// <returns>服务配置</returns>
        Models.ServiceConfiguration ParseServiceConfiguration(string content);

        /// <summary>
        /// 验证服务配置文件语法
        /// </summary>
        /// <param name="content">配置文件内容</param>
        /// <returns>验证结果</returns>
        bool ValidateServiceFileSyntax(string content);
    }
}