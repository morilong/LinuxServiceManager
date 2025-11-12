# Change: Add Authentication from AuthNetGuard

## Why
LinuxServiceManager项目目前没有任何认证和授权机制，存在安全风险。需要将AuthNetGuard项目中成熟的JWT认证系统复制过来，为系统提供基础的安全防护。

## What Changes
- 添加JWT认证依赖包和相关配置
- 复制认证服务类（AuthService、JwtService、CustomAuthenticationStateProvider）
- 添加登录页面（Login.razor）和相关UI组件
- 配置认证中间件和依赖注入
- 更新应用程序配置文件，添加管理员账号和JWT设置
- 修改路由配置，添加未认证用户的重定向逻辑

## Impact
- **Affected specs**: 添加新的认证功能规格
- **Affected code**:
  - Program.cs（添加认证中间件）
  - App.razor（添加路由保护）
  - 新增认证相关服务类
  - 新增登录页面组件
  - 配置文件更新
- **Breaking changes**: 否 - 这是纯新增功能，不影响现有功能