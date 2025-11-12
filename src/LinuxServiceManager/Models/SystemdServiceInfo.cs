namespace LinuxServiceManager.Models
{
    /// <summary>
    /// Systemd 服务信息模型
    /// </summary>
    public class SystemdServiceInfo
    {
        /// <summary>
        /// 服务名称
        /// </summary>
        public string Name { get; set; } = string.Empty;

        /// <summary>
        /// 服务描述
        /// </summary>
        public string Description { get; set; } = string.Empty;

        /// <summary>
        /// 服务状态 (active, inactive, failed, etc.)
        /// </summary>
        public string Status { get; set; } = string.Empty;

        /// <summary>
        /// 是否正在运行
        /// </summary>
        public bool IsActive { get; set; }

        /// <summary>
        /// 是否启用自启动
        /// </summary>
        public bool IsEnabled { get; set; }

        /// <summary>
        /// 服务文件路径
        /// </summary>
        public string UnitFile { get; set; } = string.Empty;

        /// <summary>
        /// 最后加载时间
        /// </summary>
        public DateTime? LastLoaded { get; set; }

        /// <summary>
        /// 是否为自定义服务（由本应用创建）
        /// </summary>
        public bool IsCustomService { get; set; }

        /// <summary>
        /// 服务运行时间
        /// </summary>
        public TimeSpan? RunningTime { get; set; }

        /// <summary>
        /// 主进程ID
        /// </summary>
        public int? MainPid { get; set; }

        /// <summary>
        /// 服务类型
        /// </summary>
        public string Type { get; set; } = string.Empty;
    }
}