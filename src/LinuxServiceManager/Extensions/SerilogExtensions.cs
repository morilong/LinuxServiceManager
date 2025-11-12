using Serilog.Events;
using Serilog.Formatting.Json;
using Serilog.Formatting;
using System.Text.RegularExpressions;

namespace Serilog;

/// <summary>
/// Serilog 扩展方法
/// </summary>
public static class SerilogExtensions
{
    /// <summary>
    /// 配置 Serilog 日志
    /// </summary>
    /// <param name="builder">WebApplicationBuilder</param>
    public static void UseSerilog(this WebApplicationBuilder builder)
    {
        var config = builder.Configuration;

        if (config.GetSection("Serilog").Exists())
        {
            // 如果存在标准的 Serilog 配置节，直接使用
            Log.Logger = new LoggerConfiguration()
                .ReadFrom.Configuration(config)
                .CreateLogger();
        }
        else
        {
            // 使用自定义的 SerilogCustom 配置
            ConfigureCustomSerilog(config);
        }

        // 配置 Host 使用 Serilog
        builder.Host.UseSerilog();
    }

    /// <summary>
    /// 配置自定义 Serilog
    /// </summary>
    /// <param name="config">配置对象</param>
    private static void ConfigureCustomSerilog(IConfiguration config)
    {
        // 获取最小日志级别
        if (!Enum.TryParse<LogEventLevel>(config["SerilogCustom:MinimumLevel"], true, out var minimumLevel))
            minimumLevel = LogEventLevel.Debug;

        // 创建基础日志配置
        var logConfig = new LoggerConfiguration()
            .MinimumLevel.Is(minimumLevel)
            .Enrich.FromLogContext()
            .Enrich.WithThreadId()
            .WriteTo.Console();

        // 获取公共配置项的辅助方法
        string GetSection(IConfigurationSection section, string key)
        {
            var value = section[key];
            return value ?? config[$"SerilogCustom:WriteToFileCommonItem:{key}"] ?? string.Empty;
        }

        // 配置文件日志输出
        var writeToFiles = config.GetSection("SerilogCustom:WriteToFile").GetChildren();
        foreach (var item in writeToFiles)
        {
            var levelString = item["Level"];
            if (string.IsNullOrEmpty(levelString))
                continue;

            var level = Enum.Parse<LogEventLevel>(levelString);
            var path = item["path"];

            if (string.IsNullOrEmpty(path))
                continue;

           logConfig = logConfig.WriteTo.Logger(lc => lc
                .Filter.ByIncludingOnly(le => le.Level == level)
                .WriteTo.File(
                    new CustomJsonFormatter(),
                    path: path,
                    rollingInterval: Enum.Parse<RollingInterval>(GetSection(item, "rollingInterval")),
                    fileSizeLimitBytes: long.Parse(GetSection(item, "fileSizeLimitBytes")),
                    rollOnFileSizeLimit: bool.Parse(GetSection(item, "rollOnFileSizeLimit")),
                    retainedFileCountLimit: int.Parse(GetSection(item, "retainedFileCountLimit"))
                ));
        }

        // 创建并设置全局 Logger
        Log.Logger = logConfig.CreateLogger();
    }
}

/// <summary>
/// 自定义 JSON 格式化器，使用自定义时间戳格式
/// </summary>
public class CustomJsonFormatter : ITextFormatter
{
    public void Format(LogEvent logEvent, TextWriter output)
    {
        using var ms = new MemoryStream();
        using var sw = new StreamWriter(ms);
        new JsonFormatter(renderMessage: true).Format(logEvent, sw);
        sw.Flush();
        ms.Position = 0;
        using var sr = new StreamReader(ms);
        var originalJson = sr.ReadToEnd();
        var modifiedJson = ReplaceTimestampFormat(originalJson, logEvent.Timestamp);
        output.Write(modifiedJson);
    }

    private string ReplaceTimestampFormat(string json, DateTimeOffset timestamp)
    {
        var customTimestamp = timestamp.LocalDateTime.ToString("yyyy-MM-dd HH:mm:ss.ffffff");
        var timestampPattern = @"""Timestamp"":""[^""]+""";
        var replacement = $@"""Timestamp"":""{customTimestamp}""";
        return Regex.Replace(json, timestampPattern, replacement);
    }
}

