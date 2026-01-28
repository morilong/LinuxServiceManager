
# Linux Service Manager

一个基于 .NET 9 Blazor Server 的 Web 应用程序，提供图形化界面来管理 Linux systemd 服务。

![界面预览](https://gitee.com/morilong/linux-service-manager/raw/master/src/LinuxServiceManager/wwwroot/images/interface-preview.gif)

## ✨ 功能特性

### 🎯 核心功能
- **服务管理**: 启动、停止、重启、重载系统服务
- **自启动控制**: 启用/禁用服务自启动
- **服务文件管理**: 创建、编辑、删除自定义服务配置文件
- **服务日志查看**: 实时查看和管理服务日志
- **实时状态监控**: 自动刷新服务状态和系统信息
- **搜索和过滤**: 按名称、描述搜索，按状态过滤服务
- **操作审计**: 详细的操作日志记录和查询

### 🛡️ 安全特性
- **JWT 身份认证**: 基于 Token 的安全登录机制
- **权限控制**: 严格的操作权限验证
- **命令参数验证**: 防止命令注入攻击
- **操作审计**: 完整的操作日志追踪

### 💻 用户体验
- **现代化界面**: 响应式设计，适配各种设备
- **直观操作**: 确认对话框防止误操作
- **实时反馈**: 操作结果即时显示
- **错误处理**: 友好的错误消息提示
- **双页面设计**: 分别管理系统服务和自定义服务

## 🏗️ 技术架构

- **前端框架**: Blazor Server (.NET 9.0)
- **后端**: ASP.NET Core 9.0
- **身份认证**: JWT Bearer Token
- **日志系统**: Serilog 结构化日志
- **架构模式**: MVC 模式，依赖注入，服务分层

## 🚀 快速开始

### 系统要求
- Linux 操作系统（支持 systemd）
- .NET 9.0 SDK 或 Runtime
- 具有 sudo 权限的系统账户


## 🚀 快速开始

### 快速安装

1. **克隆项目**
```bash
git clone https://gitee.com/morilong/linux-service-manager.git
cd linux-service-manager
```
或
```bash
git clone https://github.com/morilong/LinuxServiceManager.git
cd LinuxServiceManager
```

2. **构建和运行**
```bash
# 启动应用程序
dotnet run --project src/LinuxServiceManager

# 构建解决方案
dotnet build
```

3. **访问应用**
   - 打开浏览器访问 `http://localhost:30100`
   - 默认管理员账户：`admin / 123456`

### 生产部署

```bash
# 发布独立版本（适用于没有 .NET Runtime 的环境）
dotnet publish -c Release -r linux-x64 --self-contained true src/LinuxServiceManager
# 生成的可执行文件在：src/LinuxServiceManager/bin/Release/net9.0/linux-x64/publish

# 发布依赖版本（适用于已安装 .NET Runtime 的环境）
dotnet publish -c Release src/LinuxServiceManager
# 生成的可执行文件在：src/LinuxServiceManager/bin/Release/net9.0/publish

```

## 📖 使用说明

### 系统登录
- 使用 `appsettings.json` 中配置的管理员账户登录
- 默认账户：`admin / 123456`（生产环境请修改）

### 系统服务管理（Services 页面）
1. **查看服务**: 浏览所有系统服务及其状态
2. **搜索服务**: 使用搜索框按服务名称或描述搜索
3. **过滤服务**: 点击状态标签过滤（运行中、已停止、失败等）
4. **操作服务**: 使用操作按钮进行启动、停止、重启、重载等
5. **管理自启动**: 启用或禁用服务的开机自启动
6. **查看服务文件**: 查看服务的 systemd 配置文件

### 自定义服务管理（MyServices 页面）
1. **创建服务**:
   - 点击"创建服务"按钮
   - 填写服务名称、描述、执行命令、工作目录等信息
   - 配置重启策略、用户权限等高级选项
   - 保存服务文件到系统
2. **编辑服务**: 修改已有自定义服务的配置
3. **删除服务**: 删除不需要的自定义服务文件
4. **查看日志**: 实时查看和管理服务运行日志

### 操作日志（Logs 页面）
- 查看所有服务操作的详细记录
- 按用户、服务、操作类型、时间范围过滤
- 支持搜索和分页显示


## 📁 项目结构

```
LinuxServiceManager/
├── LinuxServiceManager.sln                # 解决方案文件
├── src/                                   # 源代码目录
│   └── LinuxServiceManager/               # 主应用程序
│       ├── Components/                    # Blazor 组件
│       ├── Configuration/                 # 配置模型
│       ├── Extensions/                    # 扩展方法
│       ├── Interfaces/                    # 接口定义
│       ├── Models/                        # 数据模型
│       ├── Pages/                         # Razor 页面
│       ├── Services/                      # 业务服务层
│       ├── Program.cs                     # 程序入口点
│       ├── appsettings.json               # 应用配置文件
├── tests/                                 # 测试项目
│   ├── LinuxServiceManager.UnitTests/     # 单元测试
│   └── LinuxServiceManager.IntegrationTests/ # 集成测试
└── ProjectStructure.md                    # 项目结构文档
└── README.md                              # 项目说明文档
```

[点此查看详细的项目结构](https://gitee.com/morilong/linux-service-manager/blob/master/ProjectStructure.md)


## 🛠️ 开发指南

### 本地开发环境
1. **环境准备**
```bash
# 确保已安装 .NET 9.x SDK
dotnet --info

# 克隆项目
git clone https://gitee.com/morilong/linux-service-manager.git
cd linux-service-manager
```

2. **开发模式运行**
```bash
# 启动开发服务器（带热重载）
dotnet watch --project src/LinuxServiceManager

# 或者直接运行
dotnet run --project src/LinuxServiceManager
```

3. **调试和测试**
```bash
# 构建项目
dotnet build

# 运行所有测试
dotnet test

# 运行特定测试项目
dotnet test tests/LinuxServiceManager.UnitTests
dotnet test tests/LinuxServiceManager.IntegrationTests

# 运行测试并生成覆盖率报告
dotnet test --collect:"XPlat Code Coverage"
```

### 代码规范
- 遵循 C# 编码规范和 .NET 命名约定
- 使用适当的访问修饰符和注释
- 保持代码简洁和可维护性
- 新功能需要编写对应的单元测试

### 添加新功能
1. 在相应的目录中添加模型、服务或页面
2. 更新 `Program.cs` 中的依赖注入配置
3. 遵循现有的代码风格和架构模式
4. 编写单元测试验证功能
5. 更新相关文档

## ⚠️ 故障排除

### 常见问题

**Q: 应用启动失败**
- 确认 .NET 9.0 SDK 或 Runtime 已正确安装
- 检查端口 30100 是否被其他程序占用
- 查看控制台输出的详细错误信息

**Q: 服务操作失败**
- 验证当前用户是否具有 sudo 权限
- 确认 sudo 配置是否允许执行 systemctl 命令
- 检查服务文件是否存在且格式正确

**Q: 权限被拒绝**
- 确保应用运行用户具有执行 systemctl 命令的权限
- 检查 `/etc/systemd/system/` 目录的写权限
- 验证 sudoers 配置是否正确

**Q: 无法访问服务文件**
- 确认服务文件路径正确（默认：`/etc/systemd/system/`）
- 检查文件权限设置
- 验证服务名称是否有效

### 日志查看

应用使用 Serilog 进行日志记录，日志文件位于 `Logs/` 目录：

```bash
# 查看信息级别日志
tail -f Logs/info-<date>.log

# 查看错误日志
tail -f Logs/error-<date>.log

# 查看调试日志
tail -f Logs/debug-<date>.log

# 实时查看所有日志
tail -f Logs/*.log
```

## 🔧 配置说明

主要配置文件 `appsettings.json`：

```json
{
  "Application": {
    "SiteTitle": "Linux 服务管理平台"
  },
  "Admin": {
    "Username": "admin",           // 管理员用户名
    "Password": "123456"           // 管理员密码（生产环境请修改）
  },
  "SystemdService": {
    "ServiceDirectory": "/etc/systemd/system",  // 服务文件目录
    "ServiceNamePrefix": "lsm-"                 // 自定义服务名前缀
  },
  "JwtSettings": {
    "SecretKey": "your-super-secret-key-at-least-32-characters-long",
    "ExpiresInHours": 24                       // Token 有效期（1天）
  }
}
```

### 📌 重要提示

**⚠️ 安全警告**: 本应用需要系统级权限来管理 systemd 服务，请在生产环境中：
- 修改默认的管理员密码
- 修改 JwtSettings SecretKey
- 配置防火墙规则限制访问

---

## ⚠️ 安全提醒

**本项目由 AI 生成代码，可能存在安全漏洞，仅适合内部管理员内网使用。**

---

## 💬 联系作者

**添加微信时请说明来意。**

![作者微信](https://gitee.com/morilong/linux-service-manager/raw/master/src/LinuxServiceManager/wwwroot/images/wechat-morilong.png)