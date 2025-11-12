using LinuxServiceManager.Models;
using Microsoft.Extensions.Logging;
using System.Text;
using System.Text.Json;
using System.Text.RegularExpressions;

namespace LinuxServiceManager.Services
{
    /// <summary>
    /// 操作日志服务
    /// </summary>
    public class OperationLogService
    {
        private readonly ILogger<OperationLogService> _logger;
        private readonly string _logsDirectory;

        public OperationLogService(ILogger<OperationLogService> logger, IWebHostEnvironment env)
        {
            _logger = logger;
            // 获取程序运行目录下的Logs文件夹
            _logsDirectory = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Logs");
            if (env.IsDevelopment())
            {
                _logsDirectory = _logsDirectory.Replace("/bin/Debug/net9.0", "");
            }
            _logger.LogInformation("操作日志目录：" + _logsDirectory);
        }

        /// <summary>
        /// 获取操作日志
        /// </summary>
        public async Task<LogQueryResponse> GetOperationLogsAsync(LogQueryRequest request)
        {
            try
            {
                _logger.LogInformation("获取操作日志: 级别: {Level}, 行数: {Lines}, 关键词: {Keyword}",
                    request.Level, request.Lines, request.SearchKeyword);

                if (!Directory.Exists(_logsDirectory))
                {
                    return new LogQueryResponse
                    {
                        Success = false,
                        ErrorMessage = "日志目录不存在",
                        ServiceName = "Operation Logs"
                    };
                }

                var logEntries = new List<LogEntry>();

                // 获取所有.log文件
                var logFiles = Directory.GetFiles(_logsDirectory, "*.log")
                    .OrderByDescending(f => f)
                    .ToList();

                foreach (var logFile in logFiles)
                {
                    var fileName = Path.GetFileNameWithoutExtension(logFile);

                    // 解析日志级别和日期
                    if (TryParseLogLevel(fileName, out var fileLevel, out var fileDate))
                    {
                        var entries = await ParseLogFileAsync(logFile, fileLevel, fileDate);
                        logEntries.AddRange(entries);
                    }
                }

                // 应用过滤条件
                var filteredEntries = ApplyFilters(logEntries, request);

                // 按时间倒序排列并限制行数
                var orderedEntries = filteredEntries
                    .OrderByDescending(e => e.Timestamp)
                    .Take(request.Lines)
                    .ToList();

                return new LogQueryResponse
                {
                    Success = true,
                    LogEntries = orderedEntries,
                    TotalCount = filteredEntries.Count,
                    ServiceName = "Operation Logs"
                };
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "获取操作日志失败");
                return new LogQueryResponse
                {
                    Success = false,
                    ErrorMessage = ex.Message,
                    ServiceName = "Operation Logs"
                };
            }
        }

        /// <summary>
        /// 解析日志文件名获取日志级别和日期
        /// </summary>
        private bool TryParseLogLevel(string fileName, out Models.LogLevel level, out DateTime date)
        {
            level = Models.LogLevel.Info;
            date = DateTime.MinValue;

            // 匹配格式: level-YYYYMMDD.log
            var match = Regex.Match(fileName, @"^(debug|info|warn|error|fatal)-(\d{8})$", RegexOptions.IgnoreCase);

            if (match.Success)
            {
                var levelStr = match.Groups[1].Value.ToLowerInvariant();
                var dateStr = match.Groups[2].Value;

                level = levelStr switch
                {
                    "debug" => Models.LogLevel.Debug,
                    "info" => Models.LogLevel.Info,
                    "warn" => Models.LogLevel.Warning,
                    "error" => Models.LogLevel.Error,
                    "fatal" => Models.LogLevel.Critical,
                    _ => Models.LogLevel.Info
                };

                if (DateTime.TryParseExact(dateStr, "yyyyMMdd", null, System.Globalization.DateTimeStyles.None, out date))
                {
                    return true;
                }
            }

            return false;
        }

        /// <summary>
        /// 解析日志文件（仅支持 JSON 格式）
        /// </summary>
        private async Task<List<LogEntry>> ParseLogFileAsync(string filePath, Models.LogLevel fileLevel, DateTime fileDate)
        {
            var entries = new List<LogEntry>();

            try
            {
                var lines = await File.ReadAllLinesAsync(filePath, Encoding.UTF8);

                foreach (var line in lines)
                {
                    if (string.IsNullOrWhiteSpace(line))
                        continue;

                    var entry = ParseJsonLogLine(line, fileLevel);
                    if (entry != null)
                    {
                        entries.Add(entry);
                    }
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "解析日志文件失败: {FilePath}", filePath);
            }

            return entries;
        }




        /// <summary>
        /// 解析 JSON 格式的日志行
        /// </summary>
        private LogEntry? ParseJsonLogLine(string line, Models.LogLevel defaultLevel)
        {
            try
            {
                using var document = JsonDocument.Parse(line);
                var root = document.RootElement;

                // 解析时间戳
                var timestamp = DateTime.Now;
                if (root.TryGetProperty("Timestamp", out var timestampElement))
                {
                    if (timestampElement.TryGetDateTime(out var ts))
                    {
                        timestamp = ts;
                    }
                    else if (timestampElement.GetString() is string tsString &&
                             DateTime.TryParse(tsString, out var parsedTs))
                    {
                        timestamp = parsedTs;
                    }
                }

                // 解析日志级别
                var level = defaultLevel;
                if (root.TryGetProperty("Level", out var levelElement))
                {
                    var levelStr = levelElement.GetString();
                    if (!string.IsNullOrEmpty(levelStr))
                    {
                        level = levelStr.ToLowerInvariant() switch
                        {
                            "verbose" or "debug" => Models.LogLevel.Debug,
                            "information" or "info" => Models.LogLevel.Info,
                            "warning" or "warn" => Models.LogLevel.Warning,
                            "error" => Models.LogLevel.Error,
                            "critical" or "fatal" => Models.LogLevel.Critical,
                            _ => defaultLevel
                        };
                    }
                }

                string message = "";
                if (root.TryGetProperty("RenderedMessage", out var renderedMessage))
                {
                    message = renderedMessage.GetString() ?? "";
                }
                if (root.TryGetProperty("Exception", out var exception))
                {
                    message += Environment.NewLine + exception.GetString();
                }

                var properties = new Dictionary<string, object?>();
                // 解析 Properties 中的所有属性用于占位符替换
                if (root.TryGetProperty("Properties", out var propertiesElement))
                {
                    foreach (var property in propertiesElement.EnumerateObject())
                    {
                        properties[property.Name] = GetPropertyValue(property.Value);
                    }
                }

                // 解析来源上下文
                var sourceContext = "";
                if (properties.TryGetValue("SourceContext", out var scValue))
                {
                    sourceContext = scValue?.ToString() ?? "";
                }

                // 解析线程ID
                int? threadId = null;
                if (properties.TryGetValue("ThreadId", out var tidValue) && tidValue is int tidInt)
                {
                    threadId = tidInt;
                }

                var serviceName = string.IsNullOrEmpty(sourceContext) ? "LinuxServiceManager" : sourceContext;

                return new LogEntry
                {
                    Timestamp = timestamp,
                    Level = level,
                    Message = message,
                    RawLine = line,
                    ServiceName = serviceName,
                    ProcessId = threadId
                };
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "解析 JSON 日志行失败: {Line}", line);

                // 如果 JSON 解析失败，创建一个基本的日志条目
                return new LogEntry
                {
                    Timestamp = DateTime.Now,
                    Level = defaultLevel,
                    Message = line.Trim(),
                    RawLine = line,
                    ServiceName = "LinuxServiceManager"
                };
            }
        }

        /// <summary>
        /// 获取 JSON 属性值的字符串表示
        /// </summary>
        private object? GetPropertyValue(JsonElement element)
        {
            return element.ValueKind switch
            {
                JsonValueKind.String => element.GetString(),
                JsonValueKind.Number => element.TryGetInt64(out var longValue) ? longValue : element.GetDouble(),
                JsonValueKind.True => true,
                JsonValueKind.False => false,
                JsonValueKind.Null => null,
                _ => element.ToString()
            };
        }

        /// <summary>
        /// 应用过滤条件
        /// </summary>
        private List<LogEntry> ApplyFilters(List<LogEntry> logEntries, LogQueryRequest request)
        {
            var filtered = logEntries.AsEnumerable();

            // 应用日志级别过滤
            if (request.Level.HasValue)
            {
                filtered = filtered.Where(log => log.Level == request.Level.Value);
            }

            // 应用搜索关键词过滤
            if (!string.IsNullOrEmpty(request.SearchKeyword))
            {
                filtered = filtered.Where(log =>
                    log.Message.Contains(request.SearchKeyword, StringComparison.OrdinalIgnoreCase) ||
                    log.RawLine.Contains(request.SearchKeyword, StringComparison.OrdinalIgnoreCase)
                );
            }

            // 应用时间范围过滤
            if (request.Since.HasValue)
            {
                filtered = filtered.Where(log => log.Timestamp >= request.Since.Value);
            }

            if (request.Until.HasValue)
            {
                filtered = filtered.Where(log => log.Timestamp <= request.Until.Value);
            }

            return filtered.ToList();
        }

        /// <summary>
        /// 获取可用的日志文件列表
        /// </summary>
        public List<LogFileModel> GetAvailableLogFiles()
        {
            var logFiles = new List<LogFileModel>();

            if (!Directory.Exists(_logsDirectory))
                return logFiles;

            try
            {
                var files = Directory.GetFiles(_logsDirectory, "*.log")
                    .Select(f => new FileInfo(f))
                    .OrderByDescending(f => f.Name);

                foreach (var file in files)
                {
                    var fileName = Path.GetFileNameWithoutExtension(file.Name);

                    if (TryParseLogLevel(fileName, out var level, out var date))
                    {
                        logFiles.Add(new LogFileModel
                        {
                            FileName = file.Name,
                            Level = level,
                            Date = date,
                            Size = file.Length,
                            FullPath = file.FullName
                        });
                    }
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "获取日志文件列表失败");
            }

            return logFiles;
        }
    }

    /// <summary>
    /// 日志文件模型
    /// </summary>
    public class LogFileModel
    {
        public string FileName { get; set; } = string.Empty;
        public Models.LogLevel Level { get; set; }
        public DateTime Date { get; set; }
        public long Size { get; set; }
        public string FullPath { get; set; } = string.Empty;
    }
}