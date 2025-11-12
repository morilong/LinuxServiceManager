
# 📁 项目结构

```
LinuxServiceManager/
├── LinuxServiceManager.sln                # 解决方案文件
├── src/                                   # 源代码目录
│   └── LinuxServiceManager/               # 主应用程序
│       ├── Components/                    # Blazor 组件
│       │   └── ServiceLogViewer.razor     # 服务日志查看器组件
│       ├── Configuration/                 # 配置模型
│       │   ├── ApplicationSettings.cs     # 应用程序配置
│       │   └── SystemdServiceSettings.cs  # systemd 服务配置
│       ├── Extensions/                    # 扩展方法
│       │   └── SerilogExtensions.cs       # Serilog 日志扩展
│       ├── Interfaces/                    # 接口定义
│       │   ├── IServiceConfigurationParser.cs  # 服务配置解析接口
│       │   ├── IServiceFileService.cs     # 服务文件操作接口
│       │   ├── IServiceLogService.cs      # 服务日志接口
│       │   ├── IServiceOperationService.cs # 服务操作接口
│       │   ├── IServiceQueryService.cs    # 服务查询接口
│       │   └── ISystemdCommandExecutor.cs # systemd 命令执行接口
│       ├── Models/                        # 数据模型
│       │   ├── CommandResult.cs           # 命令执行结果模型
│       │   ├── LogEntry.cs                # 日志条目模型
│       │   ├── LogQueryRequest.cs         # 日志查询请求模型
│       │   ├── LoginModel.cs              # 登录模型
│       │   ├── ServiceFileContent.cs      # 服务文件内容模型
│       │   ├── ServiceOperationResult.cs  # 服务操作结果模型
│       │   ├── SystemStatus.cs            # 系统状态模型
│       │   └── SystemdServiceInfo.cs      # systemd 服务信息模型
│       ├── Pages/                         # Razor 页面
│       │   ├── Index.razor                # 首页
│       │   ├── Login.razor                # 登录页面
│       │   ├── Services.razor             # 系统服务管理页面
│       │   ├── MyServices.razor           # 自定义服务管理页面
│       │   └── Logs.razor                 # 操作日志页面
│       ├── Services/                      # 业务服务层
│       │   ├── AuthService.cs             # 认证服务
│       │   ├── ConfigurationService.cs    # 配置服务
│       │   ├── JwtService.cs              # JWT Token 服务
│       │   ├── OperationLogService.cs     # 操作日志服务
│       │   ├── ServiceConfigurationParser.cs  # 服务配置解析器
│       │   ├── ServiceFileService.cs      # 服务文件操作服务
│       │   ├── ServiceLogService.cs       # 服务日志服务
│       │   ├── ServiceOperationService.cs # 服务操作服务
│       │   ├── ServiceQueryService.cs     # 服务查询服务
│       │   ├── SystemStatusService.cs     # 系统状态服务
│       │   └── SystemdCommandExecutor.cs  # systemd 命令执行器
│       ├── Properties/                    # 项目属性
│       │   └── launchSettings.json        # 启动配置
│       ├── wwwroot/                       # 静态资源
│       │   ├── css/                       # 样式文件
│       │   └── js/                        # JavaScript 文件
│       ├── Logs/                          # 日志文件目录
│       ├── MainLayout.razor               # 主布局组件
│       ├── App.razor                      # 应用程序根组件
│       ├── _Imports.razor                 # 全局导入
│       ├── Program.cs                     # 程序入口点
│       ├── appsettings.json               # 应用配置文件
│       ├── appsettings.Development.json   # 开发环境配置
│       └── LinuxServiceManager.csproj     # 项目文件
├── tests/                                 # 测试项目
│   ├── LinuxServiceManager.UnitTests/     # 单元测试
│   │   ├── Infrastructure/                # 测试基础设施
│   │   │   ├── MockFactory.cs             # Mock 对象工厂
│   │   │   ├── ServiceTestBase.cs         # 服务测试基类
│   │   │   └── TestDataBuilders.cs        # 测试数据构建器
│   │   ├── Services/                      # 服务单元测试
│   │   │   ├── MockServiceFileService.cs  # Mock 服务文件服务
│   │   │   ├── ServiceFileServiceTests.cs # 服务文件服务测试
│   │   │   ├── ServiceOperationServiceTests.cs # 服务操作服务测试
│   │   │   ├── ServiceQueryServiceTests.cs # 服务查询服务测试
│   │   │   └── SystemdCommandExecutorTests.cs # 命令执行器测试
│   │   └── LinuxServiceManager.UnitTests.csproj # 单元测试项目文件
│   └── LinuxServiceManager.IntegrationTests/ # 集成测试
│       └── LinuxServiceManager.IntegrationTests.csproj # 集成测试项目文件
└── README.md                              # 项目说明文档
```
