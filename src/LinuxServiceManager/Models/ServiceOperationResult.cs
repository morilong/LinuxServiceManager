namespace LinuxServiceManager.Models
{
    /// <summary>
    /// 服务操作结果模型
    /// </summary>
    public class ServiceOperationResult
    {
        /// <summary>
        /// 操作是否成功
        /// </summary>
        public bool Success { get; set; }

        /// <summary>
        /// 操作消息
        /// </summary>
        public string Message { get; set; } = string.Empty;

        /// <summary>
        /// 错误详情（如果有）
        /// </summary>
        public string? ErrorMessage { get; set; }

        /// <summary>
        /// 操作类型
        /// </summary>
        public ServiceOperationType OperationType { get; set; }

        /// <summary>
        /// 服务名称
        /// </summary>
        public string ServiceName { get; set; } = string.Empty;

        /// <summary>
        /// 操作执行时间
        /// </summary>
        public DateTime ExecutedAt { get; set; } = DateTime.Now;

        /// <summary>
        /// 执行用户
        /// </summary>
        public string? ExecutedBy { get; set; }

        /// <summary>
        /// 命令输出
        /// </summary>
        public string? Output { get; set; }

        /// <summary>
        /// 退出代码
        /// </summary>
        public int ExitCode { get; set; }
    }

    /// <summary>
    /// 服务操作类型枚举
    /// </summary>
    public enum ServiceOperationType
    {
        Start,
        Stop,
        Restart,
        Enable,
        Disable,
        Status,
        Create,
        Update,
        Delete,
        Reload
    }
}