namespace LinuxServiceManager.Models
{
    /// <summary>
    /// 系统状态信息模型
    /// </summary>
    public class SystemStatus
    {
        /// <summary>
        /// 总服务数
        /// </summary>
        public int TotalServices { get; set; }

        /// <summary>
        /// 运行中的服务数
        /// </summary>
        public int RunningServices { get; set; }

        /// <summary>
        /// 已停止的服务数
        /// </summary>
        public int StoppedServices { get; set; }

        /// <summary>
        /// 失败的服务数
        /// </summary>
        public int FailedServices { get; set; }

        /// <summary>
        /// 启用自启动的服务数
        /// </summary>
        public int EnabledServices { get; set; }

        /// <summary>
        /// 自定义服务数
        /// </summary>
        public int CustomServices { get; set; }

        /// <summary>
        /// 系统负载
        /// </summary>
        public string SystemLoad { get; set; } = "--";

        /// <summary>
        /// 内存使用率
        /// </summary>
        public double MemoryUsagePercent { get; set; }

        /// <summary>
        /// 磁盘使用率
        /// </summary>
        public double DiskUsagePercent { get; set; }

        /// <summary>
        /// CPU 使用率
        /// </summary>
        public double CpuUsagePercent { get; set; }

        /// <summary>
        /// 系统运行时间
        /// </summary>
        public string SystemUptime { get; set; } = "--";

        /// <summary>
        /// 最后更新时间
        /// </summary>
        public DateTime LastUpdated { get; set; } = DateTime.Now;
    }

    /// <summary>
    /// 系统基本信息模型
    /// </summary>
    public class SystemInfo
    {
        /// <summary>
        /// 主机名
        /// </summary>
        public string HostName { get; set; } = string.Empty;

        /// <summary>
        /// 操作系统
        /// </summary>
        public string OperatingSystem { get; set; } = string.Empty;

        /// <summary>
        /// 系统版本
        /// </summary>
        public string OSVersion { get; set; } = string.Empty;

        /// <summary>
        /// 总内存
        /// </summary>
        public long TotalMemory { get; set; }

        /// <summary>
        /// 可用内存
        /// </summary>
        public long AvailableMemory { get; set; }

        /// <summary>
        /// CPU 核心数
        /// </summary>
        public int CpuCores { get; set; }

        /// <summary>
        /// 系统架构
        /// </summary>
        public string Architecture { get; set; } = string.Empty;
    }
}