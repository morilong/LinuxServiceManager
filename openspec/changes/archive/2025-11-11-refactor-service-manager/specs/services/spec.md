## MODIFIED Requirements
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

## ADDED Requirements
### Requirement: 服务架构抽象层
系统SHALL提供清晰的服务架构抽象层，支持依赖注入和单元测试。

#### Scenario: 接口定义和使用
- **WHEN** 系统需要执行服务管理操作
- **THEN** 通过定义的接口（如 `IServiceQueryService`、`IServiceOperationService`）访问功能
- **AND** 支持依赖注入配置
- **AND** 便于单元测试和模拟

#### Scenario: 命令执行抽象
- **WHEN** 需要执行 systemd 命令
- **THEN** 通过 `ISystemdCommandExecutor` 接口执行
- **AND** 提供统一的命令验证和错误处理
- **AND** 支持命令模拟用于测试

#### Scenario: 服务配置解析
- **WHEN** 需要解析 systemd 服务配置文件
- **THEN** 通过 `IServiceConfigurationParser` 接口解析
- **AND** 提供统一的配置模型
- **AND** 支持配置验证和模板生成

### Requirement: 统一错误处理机制
系统SHALL提供统一的错误处理和用户反馈机制。

#### Scenario: 命令执行失败处理
- **WHEN** systemd 命令执行失败
- **THEN** 通过统一的异常处理机制捕获错误
- **AND** 显示具体的错误信息
- **AND** 提供可能的解决方案建议
- **AND** 记录详细错误日志到 `ILogger`

#### Scenario: 服务操作结果标准化
- **WHEN** 任何服务操作完成时
- **THEN** 返回标准化的 `ServiceOperationResult` 对象
- **AND** 包含操作状态、消息、错误信息等统一字段
- **AND** 便于前端统一处理和显示