# Change: 重构 Systemd 服务管理器架构

## Why
当前 `SystemdService` 类违反了单一职责原则，承担了过多职责（服务管理、日志管理、文件管理等），导致代码难以维护、测试困难，并且存在代码重复问题。重构将提高代码质量、可测试性和可维护性。

## What Changes
- **BREAKING** 重构 `SystemdService` 类，拆分为多个专注的类
- **BREAKING** 引入命令执行抽象层，提高可测试性
- **BREAKING** 统一错误处理和日志记录机制
- 添加接口定义，支持依赖注入和单元测试
- 重构服务配置解析逻辑，提高代码复用性

## Impact
- Affected specs: `services`
- Affected code:
  - `src/LinuxServiceManager/Services/SystemdService.cs` (主要重构)
  - `src/LinuxServiceManager/Services/` (新增多个服务类)
  - `src/LinuxServiceManager/Interfaces/` (新增接口定义)
  - `src/LinuxServiceManager/Models/` (可能新增模型)
  - `src/LinuxServiceManager/Program.cs` (依赖注入配置更新)