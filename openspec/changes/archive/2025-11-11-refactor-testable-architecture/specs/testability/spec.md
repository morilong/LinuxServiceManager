## ADDED Requirements
### Requirement: 测试基础设施
系统SHALL提供统一的测试基础设施，包括测试基类、Mock工厂和测试辅助方法。

#### Scenario: 测试基类使用
- **WHEN** 开发人员编写新的单元测试
- **THEN** 可以使用统一的测试基类 `ServiceTestBase`
- **AND** 自动获得常用的Mock对象和配置
- **AND** 减少测试代码的重复

#### Scenario: Mock工厂使用
- **WHEN** 需要创建复杂的Mock对象
- **WHEN** 测试需要特定的服务状态
- **THEN** 可以使用Mock工厂快速创建预配置的Mock对象
- **AND** 确保Mock对象的一致性

#### Scenario: 测试数据构建器使用
- **WHEN** 测试需要创建复杂的数据对象
- **THEN** 可以使用测试数据构建器
- **AND** 通过流畅接口配置对象属性
- **AND** 支持创建默认值和自定义值

### Requirement: 单元测试覆盖
系统SHALL为所有核心服务提供全面的单元测试覆盖。

#### Scenario: 服务查询服务测试
- **WHEN** 运行 `ServiceQueryService` 的单元测试
- **THEN** 测试所有公共方法
- **AND** 验证正常情况和异常情况
- **AND** 测试边界条件和错误处理

#### Scenario: 服务操作服务测试
- **WHEN** 运行 `ServiceOperationService` 的单元测试
- **THEN** 测试所有服务操作（启动、停止、重启等）
- **AND** 验证命令执行成功和失败的情况
- **AND** 测试权限验证和错误处理

#### Scenario: 命令执行器测试
- **WHEN** 运行 `SystemdCommandExecutor` 的单元测试
- **THEN** 测试命令执行和结果解析
- **AND** 验证sudo权限处理
- **AND** 测试命令超时和异常处理

### Requirement: 测试项目结构
系统SHALL提供清晰有序的测试项目结构。

#### Scenario: 测试文件组织
- **WHEN** 查看测试项目
- **THEN** 测试文件按功能模块组织
- **AND** 每个服务类有对应的测试类
- **AND** 测试类命名遵循 `{ClassName}Tests` 约定

#### Scenario: 测试依赖管理
- **WHEN** 运行测试
- **THEN** 所有测试依赖项都已正确配置
- **AND** 测试可以独立运行
- **AND** 测试之间没有相互依赖

### Requirement: 测试数据管理
系统SHALL提供有效的测试数据管理机制。

#### Scenario: 测试数据隔离
- **WHEN** 运行多个测试
- **THEN** 每个测试使用独立的测试数据
- **AND** 测试之间不会相互影响
- **AND** 测试数据在测试结束后自动清理

#### Scenario: 测试数据可读性
- **WHEN** 查看测试代码
- **THEN** 测试数据具有清晰的语义
- **AND** 使用有意义的变量名和常量
- **AND** 测试意图明确易懂