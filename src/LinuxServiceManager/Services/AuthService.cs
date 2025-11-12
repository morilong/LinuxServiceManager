using Microsoft.Extensions.Configuration;
using Microsoft.AspNetCore.Components.Authorization;
using Microsoft.JSInterop;
using System.Security.Claims;
using System.Text.Json;

namespace LinuxServiceManager.Services;

/// <summary>
/// 身份验证服务
/// </summary>
public class AuthService
{
    private readonly IConfiguration _configuration;
    private readonly JwtService _jwtService;
    private readonly AuthenticationStateProvider _authenticationStateProvider;

    public AuthService(IConfiguration configuration, JwtService jwtService, AuthenticationStateProvider authenticationStateProvider)
    {
        _configuration = configuration;
        _jwtService = jwtService;
        _authenticationStateProvider = authenticationStateProvider;
    }

    /// <summary>
    /// 验证管理员登录
    /// </summary>
    /// <param name="username">用户名</param>
    /// <param name="password">密码</param>
    /// <returns>是否验证成功</returns>
    public bool ValidateAdmin(string username, string password)
    {
        var adminUsername = _configuration["Admin:Username"];
        var adminPassword = _configuration["Admin:Password"];

        return username == adminUsername && password == adminPassword;
    }

    /// <summary>
    /// 登录
    /// </summary>
    /// <param name="username">用户名</param>
    /// <param name="password">密码</param>
    /// <returns>JWT token，如果登录失败返回 null</returns>
    public async Task<string?> LoginAsync(string username, string password)
    {
        if (ValidateAdmin(username, password))
        {
            var token = _jwtService.GenerateToken(username, "Admin");

            // 更新身份验证状态
            var principal = _jwtService.ValidateToken(token);
            if (principal != null)
            {
                await ((CustomAuthenticationStateProvider)_authenticationStateProvider).SetAuthenticationStateAsync(principal);
            }

            return token;
        }

        return null;
    }

    /// <summary>
    /// 登出
    /// </summary>
    public async Task LogoutAsync()
    {
        await ((CustomAuthenticationStateProvider)_authenticationStateProvider).SetAuthenticationStateAsync(null);
    }

    /// <summary>
    /// 获取当前用户
    /// </summary>
    /// <returns>当前用户身份</returns>
    public async Task<ClaimsPrincipal> GetCurrentUserAsync()
    {
        var authState = await _authenticationStateProvider.GetAuthenticationStateAsync();
        return authState.User;
    }

    /// <summary>
    /// 检查当前用户是否为管理员
    /// </summary>
    /// <returns>是否为管理员</returns>
    public async Task<bool> IsAdminAsync()
    {
        var user = await GetCurrentUserAsync();
        return user.Identity?.IsAuthenticated == true && user.IsInRole("Admin");
    }

    /// <summary>
    /// 使用 token 登录
    /// </summary>
    /// <param name="token">JWT token</param>
    /// <returns>是否登录成功</returns>
    public async Task<bool> LoginWithTokenAsync(string token)
    {
        var principal = _jwtService.ValidateToken(token);
        if (principal != null && !_jwtService.IsTokenExpired(token))
        {
            await ((CustomAuthenticationStateProvider)_authenticationStateProvider).SetAuthenticationStateAsync(principal);
            return true;
        }
        return false;
    }
}

/// <summary>
/// 自定义身份验证状态提供程序
/// </summary>
public class CustomAuthenticationStateProvider : AuthenticationStateProvider
{
    private readonly IJSRuntime _jsRuntime;
    private readonly JwtService _jwtService;
    private const string TokenKey = "auth_token";

    public CustomAuthenticationStateProvider(IJSRuntime jsRuntime, JwtService jwtService)
    {
        _jsRuntime = jsRuntime;
        _jwtService = jwtService;
    }

    public override async Task<AuthenticationState> GetAuthenticationStateAsync()
    {
        try
        {
            var token = await GetTokenFromStorage();
            if (!string.IsNullOrEmpty(token))
            {
                var principal = _jwtService.ValidateToken(token);
                if (principal != null && !_jwtService.IsTokenExpired(token))
                {
                    return new AuthenticationState(principal);
                }
                else
                {
                    // Token 无效或过期，清除存储
                    await RemoveTokenFromStorage();
                }
            }
        }
        catch
        {
            // 忽略错误，返回未认证状态
        }

        return new AuthenticationState(new ClaimsPrincipal(new ClaimsIdentity()));
    }

    /// <summary>
    /// 设置身份验证状态
    /// </summary>
    /// <param name="user">用户身份</param>
    public async Task SetAuthenticationStateAsync(ClaimsPrincipal? user)
    {
        if (user?.Identity?.IsAuthenticated == true)
        {
            // 身份验证状态由 token 控制，这里不需要额外操作
        }
        else
        {
            // 登出时清除 token
            await RemoveTokenFromStorage();
        }

        NotifyAuthenticationStateChanged(GetAuthenticationStateAsync());
    }

    /// <summary>
    /// 保存 token 到 localStorage
    /// </summary>
    /// <param name="token">JWT token</param>
    public async Task SaveTokenAsync(string token)
    {
        await _jsRuntime.InvokeVoidAsync("localStorage.setItem", TokenKey, token);
    }

    /// <summary>
    /// 从 localStorage 获取 token
    /// </summary>
    /// <returns>JWT token</returns>
    public async Task<string?> GetTokenFromStorage()
    {
        try
        {
            return await _jsRuntime.InvokeAsync<string>("localStorage.getItem", TokenKey);
        }
        catch
        {
            return null;
        }
    }

    /// <summary>
    /// 从 localStorage 移除 token
    /// </summary>
    public async Task RemoveTokenFromStorage()
    {
        try
        {
            await _jsRuntime.InvokeVoidAsync("localStorage.removeItem", TokenKey);
        }
        catch
        {
            // 忽略错误
        }
    }
}