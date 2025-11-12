namespace LinuxServiceManager.Configuration
{
    /// <summary>
    /// Systemd 服务配置设置
    /// </summary>
    public class SystemdServiceSettings
    {
        /// <summary>
        /// 服务文件目录
        /// </summary>
        public string ServiceDirectory { get; set; } = "/etc/systemd/system";

        /// <summary>
        /// 服务名称前缀
        /// </summary>
        public string ServiceNamePrefix { get; set; } = "lsm-";
    }
}