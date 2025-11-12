# 重构 Systemd 服务管理器任务清单

## 1. 创建接口定义层
- [x] 1.1 创建 `Interfaces` 目录结构
- [x] 1.2 定义 `IServiceQueryService` 接口
- [x] 1.3 定义 `IServiceOperationService` 接口
- [x] 1.4 定义 `IServiceFileService` 接口
- [x] 1.5 定义 `IServiceLogService` 接口
- [x] 1.6 定义 `ISystemdCommandExecutor` 接口
- [x] 1.7 定义 `IServiceConfigurationParser` 接口
- [ ] 1.8 为所有接口编写单元测试

## 2. 实现命令执行抽象层
- [x] 2.1 创建 `SystemdCommandExecutor` 类
- [x] 2.2 实现命令执行逻辑
- [x] 2.3 实现命令验证和参数转义
- [x] 2.4 实现统一的错误处理
- [ ] 2.5 为 `SystemdCommandExecutor` 编写单元测试

## 3. 实现配置解析器
- [x] 3.1 创建 `ServiceConfigurationParser` 类
- [x] 3.2 实现服务配置解析逻辑
- [x] 3.3 实现配置验证
- [x] 3.4 实现配置模板生成
- [ ] 3.5 为 `ServiceConfigurationParser` 编写单元测试

## 4. 实现查询服务
- [x] 4.1 创建 `ServiceQueryService` 类
- [x] 4.2 实现服务列表查询功能
- [x] 4.3 实现服务状态查询功能
- [x] 4.4 实现服务搜索功能
- [ ] 4.5 为 `ServiceQueryService` 编写单元测试

## 5. 实现操作服务
- [x] 5.1 创建 `ServiceOperationService` 类
- [x] 5.2 实现服务启动功能
- [x] 5.3 实现服务停止功能
- [x] 5.4 实现服务重启功能
- [x] 5.5 实现自启动启用/禁用功能
- [ ] 5.6 为 `ServiceOperationService` 编写单元测试

## 6. 实现文件服务
- [x] 6.1 创建 `ServiceFileService` 类
- [x] 6.2 实现服务文件创建功能
- [x] 6.3 实现服务文件读取功能
- [x] 6.4 实现服务文件更新功能
- [x] 6.5 实现服务文件删除功能
- [ ] 6.6 为 `ServiceFileService` 编写单元测试

## 7. 实现日志服务
- [x] 7.1 创建 `ServiceLogService` 类
- [x] 7.2 实现历史日志查询功能
- [x] 7.3 实现实时日志流功能
- [x] 7.4 实现日志过滤和搜索功能
- [ ] 7.5 为 `ServiceLogService` 编写单元测试

## 8. 更新依赖注入配置
- [x] 8.1 在 `Program.cs` 中注册新的服务接口
- [x] 8.2 保持原有 `SystemdService` 注册用于过渡
- [x] 8.3 验证依赖注入配置正确性

## 9. 迁移现有页面使用新服务
- [x] 9.1 更新 `Services.razor` 页面使用新服务
- [x] 9.2 更新 `MyServices.razor` 页面使用新服务
- [x] 9.3 更新 `Logs.razor` 页面使用新服务
- [ ] 9.4 验证所有页面功能正常

## 10. 集成测试和验证
- [ ] 10.1 编写集成测试覆盖所有重构功能
- [ ] 10.2 进行端到端功能测试
- [ ] 10.3 验证性能没有显著下降
- [ ] 10.4 验证错误处理机制正常工作

## 11. 清理和优化
- [x] 11.1 移除旧的 `SystemdService` 类
- [x] 11.2 清理不再使用的代码和引用
- [x] 11.3 优化代码结构和命名
- [ ] 11.4 更新文档和注释

## 12. 最终验证
- [ ] 12.1 运行所有单元测试确保通过
- [ ] 12.2 运行所有集成测试确保通过
- [ ] 12.3 进行手动功能测试验证
- [ ] 12.4 验证向后兼容性