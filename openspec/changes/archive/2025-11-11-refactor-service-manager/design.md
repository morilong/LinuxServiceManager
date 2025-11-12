# 重构 Systemd 服务管理器架构设计

## Context
当前 `SystemdService` 类（约1100行代码）承担了过多职责，包括：
- 服务查询和状态管理
- 服务操作（启动、停止、重启等）
- 服务文件管理（创建、编辑、删除）
- 服务日志查看
- 命令执行和错误处理

这导致代码难以维护、测试困难，并且存在代码重复问题。

## Goals / Non-Goals

### Goals
- 遵循单一职责原则，拆分 `SystemdService` 类
- 提高代码可测试性，支持单元测试
- 减少代码重复，提高复用性
- 统一错误处理和日志记录
- 保持向后兼容性，不改变现有API接口

### Non-Goals
- 不改变现有用户界面和用户体验
- 不添加新功能
- 不改变现有的认证和授权机制
- 不修改数据模型结构

## Decisions

### Decision: 采用接口分离原则重构服务层
我们将 `SystemdService` 拆分为多个专注的接口和实现类：

**接口定义：**
- `IServiceQueryService` - 服务查询和状态获取
- `IServiceOperationService` - 服务操作（启动、停止、重启等）
- `IServiceFileService` - 服务文件管理
- `IServiceLogService` - 服务日志查看
- `ISystemdCommandExecutor` - 命令执行抽象层
- `IServiceConfigurationParser` - 服务配置解析

**实现类：**
- `ServiceQueryService` - 实现服务查询功能
- `ServiceOperationService` - 实现服务操作功能
- `ServiceFileService` - 实现文件管理功能
- `ServiceLogService` - 实现日志查看功能
- `SystemdCommandExecutor` - 实现命令执行
- `ServiceConfigurationParser` - 实现配置解析

**Rationale：**
- 每个类有明确的单一职责
- 支持依赖注入和单元测试
- 便于扩展和维护

### Decision: 引入命令执行抽象层
创建 `ISystemdCommandExecutor` 接口来抽象命令执行逻辑：

```csharp
public interface ISystemdCommandExecutor
{
    Task<CommandResult> ExecuteCommandAsync(string command, string arguments, bool useSudo = false);
    Task<ServiceOperationResult> ExecuteServiceCommandAsync(string serviceName, string operation);
}
```

**Rationale：**
- 统一命令执行逻辑
- 便于模拟和测试
- 集中处理命令验证和错误处理

### Decision: 统一错误处理机制
所有服务操作返回标准化的 `ServiceOperationResult`：

```csharp
public class ServiceOperationResult
{
    public bool Success { get; set; }
    public string Message { get; set; } = string.Empty;
    public string? ErrorMessage { get; set; }
    public ServiceOperationType OperationType { get; set; }
    public string ServiceName { get; set; } = string.Empty;
    public string? Output { get; set; }
    public int ExitCode { get; set; }
}
```

**Rationale：**
- 统一的操作结果格式
- 便于前端统一处理
- 包含完整的错误信息

### Decision: 保持现有API兼容性
重构后的服务层将通过依赖注入提供相同的API接口，确保现有页面代码无需修改。

**Rationale：**
- 最小化重构影响
- 降低迁移风险
- 逐步迁移策略

## Alternatives considered

### Alternative 1: 在现有类中添加接口
在现有 `SystemdService` 类上添加接口定义，但不进行拆分。

**Pros：**
- 改动最小
- 风险较低

**Cons：**
- 无法解决单一职责问题
- 测试仍然困难
- 代码重复问题依然存在

**Rejected：** 无法达到重构的主要目标

### Alternative 2: 完全重写服务层
完全重写服务层，采用全新的架构设计。

**Pros：**
- 可以设计更优的架构
- 彻底解决现有问题

**Cons：**
- 风险较高
- 需要更多时间和测试
- 可能引入新的bug

**Rejected：** 风险过高，不符合渐进式重构原则

## Risks / Trade-offs

### Risk: 引入回归问题
重构可能破坏现有功能。

**Mitigation：**
- 保持API接口不变
- 编写全面的单元测试
- 进行充分的集成测试
- 逐步迁移，分阶段发布

### Risk: 性能影响
增加抽象层可能带来轻微性能开销。

**Mitigation：**
- 性能影响预计很小
- 可以通过性能测试验证
- 如果需要，可以进行性能优化

### Trade-off: 代码复杂度 vs 可维护性
增加接口和类会增加代码复杂度，但提高可维护性。

**Decision：** 优先考虑可维护性，适度的复杂度增加是可接受的

## Migration Plan

### Phase 1: 创建接口和抽象层
1. 定义所有接口
2. 创建命令执行抽象层
3. 创建配置解析器

### Phase 2: 实现新的服务类
1. 实现 `ServiceQueryService`
2. 实现 `ServiceOperationService`
3. 实现 `ServiceFileService`
4. 实现 `ServiceLogService`

### Phase 3: 更新依赖注入配置
1. 在 `Program.cs` 中注册新的服务
2. 保持原有 `SystemdService` 注册以支持过渡期

### Phase 4: 迁移页面使用新服务
1. 逐步将页面迁移到使用新服务接口
2. 验证功能正常

### Phase 5: 清理和优化
1. 移除旧的 `SystemdService` 类
2. 清理不再使用的代码
3. 优化和重构

### Rollback Plan
如果发现问题，可以快速回滚到使用原有的 `SystemdService` 实现。

## Open Questions
- 是否需要为所有服务操作添加事务支持？
- 是否应该引入事件机制来通知服务状态变化？
- 是否应该添加服务操作的重试机制？