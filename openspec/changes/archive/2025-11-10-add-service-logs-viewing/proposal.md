# Change: 为 /my-services 页面添加服务日志查看功能

## Why
为了提高服务管理的可观测性和故障排查能力，用户需要直接在 Web 界面中查看 systemd 服务的日志，而无需通过命令行工具。

## What Changes
- 在 MyServices.razor 页面中为每个服务添加"查看日志"按钮
- 实现 journalctl -u <服务名> 功能，显示最新的100条日志，支持分页查看
- 实现 journalctl -u <服务名> -f 功能，提供实时日志流
- 创建日志查看模态框组件，支持日志内容的良好展示
- 扩展 SystemdService 以支持 journalctl 命令执行

## Impact
- 受影响的规范: services (新增日志查看功能)
- 受影响的代码:
  - `/code/dotnet/LinuxServiceManager/src/LinuxServiceManager/Pages/MyServices.razor`
  - `/code/dotnet/LinuxServiceManager/src/LinuxSystemManager/Services/SystemdService.cs`
  - 可能需要创建新的日志查看组件