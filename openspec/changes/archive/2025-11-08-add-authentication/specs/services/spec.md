## ADDED Requirements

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