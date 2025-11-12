namespace LinuxServiceManager.Models
{
    /// <summary>
    /// 日志查询请求
    /// </summary>
    public class LogQueryRequest
    {
        /// <summary>
        /// 服务名称
        /// </summary>
        public string ServiceName { get; set; } = string.Empty;

        /// <summary>
        /// 日志行数限制
        /// </summary>
        public int Lines { get; set; } = 100;

        /// <summary>
        /// 日志级别过滤
        /// </summary>
        public LogLevel? Level { get; set; }

        /// <summary>
        /// 搜索关键词
        /// </summary>
        public string? SearchKeyword { get; set; }

        /// <summary>
        /// 开始时间
        /// </summary>
        public DateTime? Since { get; set; }

        /// <summary>
        /// 结束时间
        /// </summary>
        public DateTime? Until { get; set; }

        /// <summary>
        /// 是否实时跟踪
        /// </summary>
        public bool Follow { get; set; } = false;
    }

    /// <summary>
    /// 日志查询响应
    /// </summary>
    public class LogQueryResponse
    {
        /// <summary>
        /// 查询是否成功
        /// </summary>
        public bool Success { get; set; }

        /// <summary>
        /// 错误消息
        /// </summary>
        public string? ErrorMessage { get; set; }

        /// <summary>
        /// 日志条目列表
        /// </summary>
        public List<LogEntry> LogEntries { get; set; } = new();

        /// <summary>
        /// 总日志条目数
        /// </summary>
        public int TotalCount { get; set; }

        /// <summary>
        /// 查询的服务名称
        /// </summary>
        public string ServiceName { get; set; } = string.Empty;

        /// <summary>
        /// 查询时间
        /// </summary>
        public DateTime QueryTime { get; set; } = DateTime.Now;
    }
}