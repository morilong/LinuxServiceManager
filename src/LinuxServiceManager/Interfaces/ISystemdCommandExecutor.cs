using LinuxServiceManager.Models;

namespace LinuxServiceManager.Interfaces
{
    /// <summary>
    /// Systemd 命令执行器接口
    /// </summary>
    public interface ISystemdCommandExecutor
    {
        /// <summary>
        /// 执行系统命令
        /// </summary>
        /// <param name="command">命令名称</param>
        /// <param name="arguments">命令参数</param>
        /// <param name="useSudo">是否使用 sudo</param>
        /// <returns>命令执行结果</returns>
        Task<CommandResult> ExecuteCommandAsync(string command, string arguments, bool useSudo = false);

        /// <summary>
        /// 执行服务操作命令
        /// </summary>
        /// <param name="serviceName">服务名称</param>
        /// <param name="operation">操作类型</param>
        /// <returns>服务操作结果</returns>
        Task<ServiceOperationResult> ExecuteServiceCommandAsync(string serviceName, string operation);

        /// <summary>
        /// 重载 systemd 守护进程
        /// </summary>
        /// <returns>重载操作结果</returns>
        Task<ServiceOperationResult> ReloadDaemonAsync();
    }

}