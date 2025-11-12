# Change: 添加 Systemd 服务管理功能

## Why
为 Linux 系统管理员提供一个通过 Web 界面管理 systemd 服务的便捷工具，避免手动操作命令行的复杂性，提高管理效率和用户体验。

## What Changes
- 添加两列布局的管理后台（左侧侧边菜单栏，右侧主内容区）
- 实现 systemd 服务的 CRUD 操作（新建、编辑、删除 .service 文件）
- 实现服务的常用操作（启用/禁用自启动、启动、停止、重启）
- 添加服务状态监控和关键字搜索功能
- 在 `/etc/systemd/system` 创建专用目录存放 dotnet 应用的 .service 文件

## Impact
- Affected specs: services (扩展现有认证服务，添加服务管理能力)
- Affected code:
  - 新增 ServiceManagement 服务和模型
  - 新增 ServiceManagement.razor 页面
  - 更新 MainLayout.razor 实现两列布局
  - 新增 SystemdService 服务用于与系统交互
- **BREAKING**: 需要系统级权限执行 systemd 命令，应用需要以适当权限运行