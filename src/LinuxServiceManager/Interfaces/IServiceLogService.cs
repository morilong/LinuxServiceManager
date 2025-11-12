using LinuxServiceManager.Models;

namespace LinuxServiceManager.Interfaces
{
    /// <summary>
    /// 服务日志查看服务接口
    /// </summary>
    public interface IServiceLogService
    {
        /// <summary>
        /// 获取服务日志
        /// </summary>
        /// <param name="request">日志查询请求</param>
        /// <returns>日志查询响应</returns>
        Task<LogQueryResponse> GetServiceLogsAsync(LogQueryRequest request);

        /// <summary>
        /// 获取实时服务日志流
        /// </summary>
        /// <param name="serviceName">服务名称</param>
        /// <returns>日志查询响应</returns>
        Task<LogQueryResponse> GetServiceLogsRealTimeAsync(string serviceName);

        /// <summary>
        /// 获取服务日志统计信息
        /// </summary>
        /// <param name="serviceName">服务名称</param>
        /// <returns>日志统计信息</returns>
        Task<LogStatistics> GetServiceLogStatisticsAsync(string serviceName);
    }

    /// <summary>
    /// 日志统计信息
    /// </summary>
    public class LogStatistics
    {
        /// <summary>
        /// 总日志条目数
        /// </summary>
        public int TotalEntries { get; set; }

        /// <summary>
        /// 各日志级别统计
        /// </summary>
        public Dictionary<Models.LogLevel, int> LevelCounts { get; set; } = new();

        /// <summary>
        /// 日志时间范围
        /// </summary>
        public DateTime? EarliestTimestamp { get; set; }

        /// <summary>
        /// 日志时间范围
        /// </summary>
        public DateTime? LatestTimestamp { get; set; }

        /// <summary>
        /// 服务名称
        /// </summary>
        public string ServiceName { get; set; } = string.Empty;
    }
}