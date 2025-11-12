# Change: 添加自定义服务管理页面

## Why
为了将本系统创建的 lsm- 前缀服务与系统其他服务区分管理，提供一个专门的自定义服务管理界面，提升用户体验和管理效率。

## What Changes
- 新增 `/my-services` 页面，专门管理 ServiceNamePrefix 为 lsm- 的服务
- 将现有 `/services` 页面的【创建服务】按钮移动到新页面
- 新页面具备完整的自定义服务 CRUD 功能（创建、编辑、删除、启动、停止、重启、启用/禁用自启动）
- 保持 `/services` 页面只用于查看和管理系统所有服务（只读模式，自定义服务除外）
- 在导航菜单中添加【我的服务】入口

## Impact
- Affected specs: services (扩展服务管理能力，添加自定义服务专用页面)
- Affected code:
  - 新增 MyServices.razor 页面组件
  - 修改 Services.razor 页面，移除创建服务按钮，限制自定义服务操作
  - 更新 MainLayout.razor 添加新的导航菜单项
  - 重用现有的 SystemdService 服务和模型
- **BREAKING**: 改变现有用户操作流程，用户需要到新页面创建服务