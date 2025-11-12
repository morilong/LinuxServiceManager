using Microsoft.AspNetCore.Components.Authorization;
using Serilog;
using LinuxServiceManager.Services;
using LinuxServiceManager.Configuration;
using LinuxServiceManager.Interfaces;

try
{
    var builder = WebApplication.CreateBuilder(args);

    builder.UseSerilog();

    Log.Information("正在启动应用程序...");

    // 配置身份验证服务
    builder.Services.AddScoped<JwtService>();
    builder.Services.AddScoped<CustomAuthenticationStateProvider>();
    builder.Services.AddScoped<AuthenticationStateProvider>(provider =>
        provider.GetRequiredService<CustomAuthenticationStateProvider>());
    builder.Services.AddScoped<AuthService>();

    // 配置应用程序设置
    builder.Services.Configure<ApplicationSettings>(
        builder.Configuration.GetSection("Application"));

    // 配置 Systemd 服务设置
    builder.Services.Configure<SystemdServiceSettings>(
        builder.Configuration.GetSection("SystemdService"));

    // 配置重构后的服务接口
    builder.Services.AddScoped<ISystemdCommandExecutor, SystemdCommandExecutor>();
    builder.Services.AddScoped<IServiceConfigurationParser, ServiceConfigurationParser>();
    builder.Services.AddScoped<IServiceQueryService, ServiceQueryService>();
    builder.Services.AddScoped<IServiceOperationService, ServiceOperationService>();
    builder.Services.AddScoped<IServiceFileService, ServiceFileService>();
    builder.Services.AddScoped<IServiceLogService, ServiceLogService>();

    // 配置操作日志服务
    builder.Services.AddScoped<OperationLogService>();

    // 配置系统状态服务
    builder.Services.AddScoped<SystemStatusService>();

    // 配置应用程序配置服务
    builder.Services.AddScoped<ConfigurationService>();

    builder.Services.AddRazorPages();
    builder.Services.AddServerSideBlazor();

    // 配置身份验证和授权
    builder.Services.AddAuthorization();
    builder.Services.AddAuthentication();

    var app = builder.Build();

    app.UseStaticFiles();
    app.UseRouting();

    // 使用身份验证和授权中间件
    app.UseAuthentication();
    app.UseAuthorization();

    app.MapBlazorHub();
    app.MapFallbackToPage("/_Host");

    app.Run();
}
catch (Exception ex)
{
    if (System.Reflection.Assembly.GetEntryAssembly()?.GetName().Name != "ef")
    {
        Log.Fatal(ex, "应用程序启动失败");
    }
}
finally
{
    Log.CloseAndFlush();
}

// 为集成测试添加公共Program类
public partial class Program { }