# services Specification

## Purpose
TBD - created by archiving change add-authentication. Update Purpose after archive.
## Requirements
### Requirement: User Authentication Service
系统SHALL提供基于JWT的用户认证服务。

#### Scenario: Successful admin login
- **WHEN** 管理员输入正确的用户名和密码
- **THEN** 系统生成有效的JWT Token并更新认证状态
- **AND** 将Token保存到浏览器本地存储
- **AND** 重定向到管理界面

#### Scenario: Failed admin login
- **WHEN** 管理员输入错误的用户名或密码
- **THEN** 系统拒绝登录请求
- **AND** 显示错误信息提示用户检查凭据

#### Scenario: Token validation
- **WHEN** 系统收到包含JWT Token的请求
- **THEN** 验证Token的有效性和签名
- **AND** 根据验证结果授予或拒绝访问权限

#### Scenario: Automatic authentication state restoration
- **WHEN** 用户重新访问应用且本地存储中存在有效Token
- **THEN** 系统自动恢复认证状态
- **AND** 无需重新登录即可访问受保护页面

#### Scenario: Token expiration handling
- **WHEN** JWT Token过期
- **THEN** 系统清除本地存储的Token
- **AND** 将用户重定向到登录页面
- **AND** 显示会话过期提示

### Requirement: Login Page Interface
系统SHALL提供用户友好的登录界面。

#### Scenario: Login form accessibility
- **WHEN** 用户访问受保护的页面
- **THEN** 自动重定向到登录页面
- **AND** 显示包含用户名和密码字段的登录表单
- **AND** 提供清晰的验证和错误信息

#### Scenario: Login form validation
- **WHEN** 用户提交空的用户名或密码
- **THEN** 显示相应的验证错误信息
- **AND** 阻止表单提交直到验证通过

#### Scenario: Loading state during authentication
- **WHEN** 用户点击登录按钮且认证正在进行
- **THEN** 显示加载状态指示器
- **AND** 禁用登录按钮防止重复提交

### Requirement: Authentication Configuration
系统SHALL支持可配置的认证设置。

#### Scenario: Admin credentials configuration
- **WHEN** 系统启动时读取配置文件
- **THEN** 从appsettings.json加载管理员用户名和密码
- **AND** 确保配置的安全性和可维护性

#### Scenario: JWT token configuration
- **WHEN** 生成JWT Token时
- **THEN** 使用配置的密钥、发行者和有效期
- **AND** 确保Token的安全性和时效性

### Requirement: Systemd 服务管理界面
系统SHALL提供一个两列布局的管理后台界面用于管理 systemd 服务，通过重构后的服务架构实现更高的可维护性和可测试性。

#### Scenario: 管理后台布局显示
- **WHEN** 已认证用户访问服务管理页面
- **THEN** 显示左侧固定侧边菜单栏
- **AND** 右侧显示主内容区域
- **AND** 响应式设计适配不同屏幕尺寸
- **AND** 通过重构后的服务接口获取数据

#### Scenario: 侧边菜单导航
- **WHEN** 用户点击侧边菜单项
- **THEN** 右侧内容区域显示对应页面
- **AND** 当前菜单项高亮显示
- **AND** 保持左侧菜单固定可见
- **AND** 使用依赖注入的服务实例处理数据

### Requirement: Systemd 服务列表显示
系统SHALL能够通过重构的服务架构查询并显示系统中所有可管理的 systemd 服务。

#### Scenario: 服务列表加载
- **WHEN** 用户访问服务管理页面
- **THEN** 系统通过 `IServiceQueryService` 接口查询所有 systemd 服务状态
- **AND** 显示服务名称、状态、是否自启动等信息
- **AND** 按状态分类显示（运行中、已停止、已启用等）
- **AND** 使用统一的数据模型和错误处理机制

#### Scenario: 服务状态实时更新
- **WHEN** 服务状态发生变化时
- **THEN** 界面通过事件机制自动更新显示最新状态
- **AND** 状态变化有明显的视觉指示
- **AND** 更新时间戳显示
- **AND** 使用 `IServiceStatusService` 接口获取最新状态

### Requirement: Systemd 服务操作管理
系统SHALL通过重构的命令执行层支持对 systemd 服务执行常用操作。

#### Scenario: 服务启动操作
- **WHEN** 用户点击启动按钮
- **THEN** 系统通过 `IServiceOperationService` 接口执行启动命令
- **AND** 显示操作结果状态
- **AND** 记录操作日志到 `IOperationLogService`
- **AND** 使用统一的命令执行抽象层

#### Scenario: 服务停止操作
- **WHEN** 用户点击停止按钮
- **THEN** 系统通过 `IServiceOperationService` 接口执行停止命令
- **AND** 显示操作结果状态
- **AND** 记录操作日志到 `IOperationLogService`
- **AND** 使用统一的错误处理机制

#### Scenario: 服务重启操作
- **WHEN** 用户点击重启按钮
- **THEN** 系统通过 `IServiceOperationService` 接口执行重启命令
- **AND** 显示操作结果状态
- **AND** 记录操作日志到 `IOperationLogService`
- **AND** 使用统一的命令验证机制

#### Scenario: 自启动启用操作
- **WHEN** 用户启用服务自启动
- **THEN** 系统通过 `IServiceOperationService` 接口执行启用命令
- **AND** 更新自启动状态显示
- **AND** 记录操作日志到 `IOperationLogService`
- **AND** 使用依赖注入的服务实例

#### Scenario: 自启动禁用操作
- **WHEN** 用户禁用服务自启动
- **THEN** 系统通过 `IServiceOperationService` 接口执行禁用命令
- **AND** 更新自启动状态显示
- **AND** 记录操作日志到 `IOperationLogService`
- **AND** 使用统一的命令执行抽象

### Requirement: Systemd 服务文件管理
系统SHALL通过重构的文件服务层支持创建、编辑和删除 systemd 服务配置文件。

#### Scenario: 新建服务文件
- **WHEN** 用户点击新建服务按钮
- **THEN** 通过 `IServiceFileService` 接口显示服务配置表单
- **AND** 提供常用配置模板
- **AND** 验证配置文件语法
- **AND** 保存到目录 `/etc/systemd/system/`
- **AND** 使用统一的文件操作抽象

#### Scenario: 编辑服务文件
- **WHEN** 用户点击编辑服务按钮
- **THEN** 通过 `IServiceFileService` 接口显示当前服务配置内容
- **AND** 支持在线编辑配置文件
- **AND** 提供语法高亮和验证
- **AND** 保存更改并通过 `ISystemdCommandExecutor` 重载 systemd

#### Scenario: 删除服务文件
- **WHEN** 用户确认删除服务
- **THEN** 系统通过 `IServiceFileService` 接口删除对应的服务文件
- **AND** 通过 `ISystemdCommandExecutor` 执行 `systemctl daemon-reload` 重载配置
- **AND** 显示删除确认状态
- **AND** 使用统一的文件操作和命令执行层

### Requirement: 服务搜索和过滤
系统SHALL提供服务搜索和过滤功能。

#### Scenario: 关键字搜索
- **WHEN** 用户在搜索框输入关键字
- **THEN** 实时过滤显示匹配的服务
- **AND** 支持按服务名称、描述搜索
- **AND** 高亮显示匹配内容

#### Scenario: 状态过滤
- **WHEN** 用户选择状态过滤条件
- **THEN** 只显示符合状态的服务
- **AND** 支持多状态组合过滤
- **AND** 显示过滤结果数量

### Requirement: 系统权限和安全
系统SHALL确保服务管理操作的安全性。

#### Scenario: 权限验证
- **WHEN** 执行系统命令前
- **THEN** 验证当前用户是否有足够权限
- **AND** 拒绝未授权的操作请求
- **AND** 记录权限验证失败日志

#### Scenario: 命令执行安全
- **WHEN** 执行 systemd 命令时
- **THEN** 严格限制可执行的命令范围
- **AND** 转义所有用户输入参数
- **AND** 使用最小权限原则

#### Scenario: 操作审计
- **WHEN** 任何服务操作被执行
- **THEN** 记录操作用户、时间、操作类型
- **AND** 记录操作结果和详细信息
- **AND** 提供操作历史查询功能

### Requirement: 错误处理和用户反馈
系统SHALL提供完善的错误处理机制。

#### Scenario: 命令执行失败
- **WHEN** systemd 命令执行失败
- **THEN** 显示具体的错误信息
- **AND** 提供可能的解决方案建议
- **AND** 记录详细错误日志

#### Scenario: 网络连接问题
- **WHEN** 与 systemd 通信出现异常
- **THEN** 显示连接状态异常提示
- **AND** 提供重试连接选项
- **AND** 自动重连机制

#### Scenario: 加载状态指示
- **WHEN** 执行长时间操作时
- **THEN** 显示加载进度指示器
- **AND** 禁用相关操作按钮
- **AND** 提供取消操作选项

### Requirement: Systemd 服务日志查看
系统SHALL通过重构的日志服务层提供在Web界面中查看 systemd 服务日志的功能。

#### Scenario: 服务历史日志查看
- **WHEN** 用户点击服务的"查看日志"按钮
- **THEN** 系统通过 `IServiceLogService` 接口获取服务日志
- **AND** 默认显示最新的100条日志记录
- **AND** 支持分页加载更多历史日志
- **AND** 日志按时间倒序排列（最新的在前）
- **AND** 在模态框中清晰展示日志内容

#### Scenario: 服务实时日志查看
- **WHEN** 用户点击"实时日志"按钮
- **THEN** 系统通过 `IServiceLogService` 接口获取实时日志流
- **AND** 实时推送新的日志条目到界面
- **AND** 提供停止实时查看的选项
- **AND** 自动滚动到最新日志
- **AND** 显示日志时间戳和日志级别

### Requirement: 服务架构抽象层
系统SHALL提供清晰的服务架构抽象层，支持依赖注入和单元测试。

#### Scenario: 接口定义和使用
- **WHEN** 系统需要执行服务管理操作
- **THEN** 通过定义的接口（如 `IServiceQueryService`、`IServiceOperationService`）访问功能
- **AND** 支持依赖注入配置
- **AND** 便于单元测试和模拟
- **AND** 所有核心服务都有对应的接口定义

#### Scenario: 命令执行抽象
- **WHEN** 需要执行 systemd 命令
- **THEN** 通过 `ISystemdCommandExecutor` 接口执行
- **AND** 提供统一的命令验证和错误处理
- **AND** 支持命令模拟用于测试
- **AND** 接口包含所有必要的命令操作方法

#### Scenario: 服务配置解析
- **WHEN** 需要解析 systemd 服务配置文件
- **THEN** 通过 `IServiceConfigurationParser` 接口解析
- **AND** 提供统一的配置模型
- **AND** 支持配置验证和模板生成
- **AND** 支持测试时的配置模拟

### Requirement: 统一错误处理机制
系统SHALL提供统一的错误处理和用户反馈机制。

#### Scenario: 命令执行失败处理
- **WHEN** systemd 命令执行失败
- **THEN** 通过统一的异常处理机制捕获错误
- **AND** 显示具体的错误信息
- **AND** 提供可能的解决方案建议
- **AND** 记录详细错误日志到 `ILogger`
- **AND** 错误处理逻辑可测试

#### Scenario: 服务操作结果标准化
- **WHEN** 任何服务操作完成时
- **THEN** 返回标准化的 `ServiceOperationResult` 对象
- **AND** 包含操作状态、消息、错误信息等统一字段
- **AND** 便于前端统一处理和显示
- **AND** 便于测试验证操作结果

