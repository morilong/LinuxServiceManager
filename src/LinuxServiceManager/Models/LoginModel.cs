using System.ComponentModel.DataAnnotations;

namespace LinuxServiceManager.Models;

/// <summary>
/// 登录数据模型
/// </summary>
public class LoginModel
{
    [Required(ErrorMessage = "用户名不能为空")]
    public string Username { get; set; } = string.Empty;

    [Required(ErrorMessage = "密码不能为空")]
    public string Password { get; set; } = string.Empty;
}