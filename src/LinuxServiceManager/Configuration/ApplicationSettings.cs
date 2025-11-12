namespace LinuxServiceManager.Configuration
{
    /// <summary>
    /// 应用程序配置设置
    /// </summary>
    public class ApplicationSettings
    {
        /// <summary>
        /// 网站标题
        /// </summary>
        public string SiteTitle { get; set; } = "Linux Service Manager";

        /// <summary>
        /// 网站描述
        /// </summary>
        public string SiteDescription { get; set; } = "Linux systemd 服务管理平台";
    }
}