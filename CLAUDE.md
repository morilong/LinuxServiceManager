# CLAUDE.md

This file provides guidance to Claude Code (claude.ai/code) when working with code in this repository.

<!-- OPENSPEC:START -->
# OpenSpec Instructions

These instructions are for AI assistants working in this project.

Always open `@/openspec/AGENTS.md` when the request:
- Mentions planning or proposals (words like proposal, spec, change, plan)
- Introduces new capabilities, breaking changes, architecture shifts, or big performance/security work
- Sounds ambiguous and you need the authoritative spec before coding

Use `@/openspec/AGENTS.md` to learn:
- How to create and apply change proposals
- Spec format and conventions
- Project structure and guidelines

Keep this managed block so 'openspec update' can refresh the instructions.

<!-- OPENSPEC:END -->

## 常用开发命令

### 构建和运行
```bash
# 构建整个解决方案
dotnet build

# 运行主应用程序
dotnet run --project src/LinuxServiceManager

# 运行应用程序（开发模式，带热重载）
dotnet watch --project src/LinuxServiceManager

# 发布应用程序
dotnet publish -c Release src/LinuxServiceManager

# 发布独立版本（linux-x64）
dotnet publish -c Release -r linux-x64 --self-contained true src/LinuxServiceManager
```

### 测试
```bash
# 运行所有测试
dotnet test

# 运行特定测试项目
dotnet test tests/LinuxServiceManager.UnitTests
dotnet test tests/LinuxServiceManager.IntegrationTests

# 运行测试并生成覆盖率报告
dotnet test --collect:"XPlat Code Coverage"
```

## 项目架构

这是一个基于 .NET 9 Blazor Server 的 Linux systemd 服务管理 Web 应用程序。

### 核心架构模式
- **MVC 模式**: 使用 Razor Pages 和 Blazor 组件
- **依赖注入**: 通过 .NET 的 DI 容器管理服务
- **JWT 身份认证**: 基于 Token 的安全认证机制
- **命令执行模式**: 通过 `Process` 类执行 systemctl 命令

### 关键服务层

1. **SystemdService** (`src/LinuxServiceManager/Services/SystemdService.cs`):
   - 核心服务管理类，负责与 systemd 交互
   - 执行服务操作（启动、停止、重启、启用/禁用自启动）
   - 解析 systemctl 命令输出

2. **AuthService** 和 **JwtService**:
   - 处理用户身份验证和 JWT Token 管理
   - 自定义 `CustomAuthenticationStateProvider` 提供 Blazor 认证状态

3. **OperationLogService**:
   - 记录所有服务操作的审计日志
   - 支持日志查询和过滤

4. **SystemStatusService**:
   - 监控系统状态和服务健康情况

### 安全特性
- 命令参数验证防止注入攻击
- 所有 systemctl 操作都通过 sudo 执行
- JWT Token 有效期配置（默认 360 天）
- 操作审计日志记录

### 配置管理
- `SystemdServiceSettings`: 配置服务目录和服务名前缀
- `AdminSettings`: 管理员账户配置
- `JwtSettings`: JWT 配置
- Serilog 多级日志配置（debug、info、warning、error）

### 数据模型
- `SystemdServiceInfo`: 服务信息模型
- `ServiceOperationResult`: 操作结果模型
- `ServiceFileContent`: 服务文件内容模型
- `LogEntry`: 日志条目模型

### 页面结构
- `Login.razor`: 登录页面
- `Services.razor`: 主服务管理页面
- `MyServices.razor`: 自定义服务管理
- `Logs.razor`: 操作日志查看

## 开发注意事项

### 权限要求
- 应用程序需要以具有 sudo 权限的用户运行
- 确保可以对 `/etc/systemd/system` 目录进行读写操作

### 服务命名约定
- 自定义服务使用 `lsm-` 前缀（可在配置中修改）
- 服务文件存储在配置的 `ServiceDirectory` 目录中

### 日志系统
- 使用 Serilog 结构化日志
- 支持按日期和文件大小滚动
- 不同级别的日志分别存储在不同文件中

### 默认配置
- 应用运行在端口 30100
- 默认管理员账户: `admin/123456`
- JWT Token 默认有效期: 8640 小时（360天）