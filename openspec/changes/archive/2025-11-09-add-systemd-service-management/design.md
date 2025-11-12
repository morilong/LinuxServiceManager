# Systemd 服务管理功能设计文档

## Context
LinuxServiceManager 是一个基于 .NET 9 Blazor Server 的 Web 应用，已经实现了 JWT 认证功能。现在需要添加 systemd 服务管理功能，允许管理员通过 Web 界面管理系统服务。

### 当前系统状态
- 使用 Blazor Server 架构
- 已实现 JWT 认证和授权
- 具有基础的登录界面和首页
- 使用 Serilog 进行日志记录

## Goals / Non-Goals
- Goals:
  - 提供直观的 Web 界面管理 systemd 服务
  - 实现安全的系统命令执行
  - 支持服务的完整生命周期管理
  - 提供实时状态监控和搜索功能
- Non-Goals:
  - 不支持 Docker 容器管理
  - 不支持非 systemd 服务管理
  - 不修改系统级服务配置

## Decisions

### 1. 架构选择
- **Decision**: 使用 Blazor Server + 后台服务执行系统命令
- **理由**:
  - 与现有架构保持一致
  - 利用 .NET Process API 执行 systemd 命令
  - 实时更新服务状态通过 SignalR

### 2. 权限管理
- **Decision**: 应用需要以适当权限运行，使用 sudo 执行 systemd 命令
- **理由**:
  - systemd 命令需要 root 权限
  - 通过配置允许特定用户免密码执行特定命令
  - 最小化权限范围，只允许必要的 systemctl 命令

### 3. 文件存储
- **Decision**: 在 `/etc/systemd/system/` 目录下存放 .service 文件
- **理由**:
  - 避免污染系统主目录
  - 便于管理和备份
  - 符合 systemd 最佳实践

### 4. 用户界面
- **Decision**: 两列布局，左侧固定菜单，右侧动态内容
- **理由**:
  - 提供清晰的导航结构
  - 适合管理类应用的使用习惯
  - 响应式设计适配不同屏幕

## 风险与权衡

### 安全风险
- **风险**: 执行系统命令可能带来安全隐患
- **缓解措施**:
  - 严格限制可执行的命令范围
  - 输入验证和命令参数转义
  - 操作日志记录和审计

### 性能考虑
- **风险**: 频繁执行系统命令可能影响性能
- **缓解措施**:
  - 使用缓存减少重复查询
  - 异步执行长时间操作
  - 批量操作优化

### 兼容性
- **风险**: 不同 Linux 发行版的 systemd 版本差异
- **缓解措施**:
  - 使用通用的 systemctl 命令
  - 检测系统兼容性
  - 提供错误提示和降级方案

## Migration Plan

### 阶段 1: 基础架构
1. 创建 SystemdService 服务类
2. 实现基础的 systemctl 命令执行
3. 添加权限配置说明

### 阶段 2: 核心功能
1. 实现服务列表和状态查询
2. 添加服务操作（启动、停止、重启）
3. 实现自启动管理

### 阶段 3: 高级功能
1. 添加服务文件编辑功能
2. 实现搜索和过滤
3. 添加操作历史和日志

### 阶段 4: 用户界面
1. 设计两列布局
2. 创建服务管理页面
3. 优化用户体验

## Open Questions

1. **权限配置**: 如何安全地配置 sudo 权限而不影响系统安全？
2. **并发处理**: 多个用户同时操作服务时的处理策略？
3. **错误处理**: 系统命令执行失败时的用户体验？
4. **性能监控**: 如何监控系统操作的性能和资源使用？

## 技术细节

### 系统命令映射
```csharp
// 服务状态查询
systemctl status [service-name]
systemctl is-active [service-name]
systemctl is-enabled [service-name]

// 服务操作
systemctl start [service-name]
systemctl stop [service-name]
systemctl restart [service-name]
systemctl enable [service-name]
systemctl disable [service-name]

// 服务管理
systemctl daemon-reload
systemctl list-units --type=service
```

### 配置文件模板
```ini
[Unit]
Description={Description}
After=network.target

[Service]
Type=simple
User={User}
WorkingDirectory={WorkingDirectory}
ExecStart={ExecStart}
Restart={RestartPolicy}

[Install]
WantedBy=multi-user.target
```
