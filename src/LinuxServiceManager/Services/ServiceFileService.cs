using LinuxServiceManager.Configuration;
using LinuxServiceManager.Interfaces;
using LinuxServiceManager.Models;
using Microsoft.Extensions.Options;

namespace LinuxServiceManager.Services
{
    /// <summary>
    /// 服务文件管理服务
    /// </summary>
    public class ServiceFileService : IServiceFileService
    {
        private readonly ILogger<ServiceFileService> _logger;
        private readonly SystemdServiceSettings _settings;
        private readonly ISystemdCommandExecutor _commandExecutor;
        private readonly IServiceConfigurationParser _configurationParser;

        public ServiceFileService(
            ILogger<ServiceFileService> logger,
            IOptions<SystemdServiceSettings> settings,
            ISystemdCommandExecutor commandExecutor,
            IServiceConfigurationParser configurationParser)
        {
            _logger = logger;
            _settings = settings.Value;
            _commandExecutor = commandExecutor;
            _configurationParser = configurationParser;
        }

        /// <summary>
        /// 创建服务文件
        /// </summary>
        public async Task<ServiceOperationResult> CreateServiceFileAsync(ServiceFileContent serviceFile)
        {
            try
            {
                var filePath = GetServiceFilePath(serviceFile.ServiceName);

                // 更新服务文件的路径（使用配置生成的路径）
                serviceFile.FilePath = filePath;

                // 检查文件是否已存在
                if (FileExists(filePath))
                {
                    return new ServiceOperationResult
                    {
                        Success = false,
                        Message = "服务文件已存在",
                        ErrorMessage = $"Service file {filePath} already exists",
                        OperationType = ServiceOperationType.Create,
                        ServiceName = serviceFile.ServiceName
                    };
                }

                // 验证服务文件语法
                if (!_configurationParser.ValidateServiceFileSyntax(serviceFile.Content))
                {
                    return new ServiceOperationResult
                    {
                        Success = false,
                        Message = "服务文件语法无效",
                        ErrorMessage = "Service file syntax is invalid",
                        OperationType = ServiceOperationType.Create,
                        ServiceName = serviceFile.ServiceName
                    };
                }

                // 写入文件
                await WriteFileAsync(filePath, serviceFile.Content);

                // 重载 systemd
                var reloadResult = await _commandExecutor.ReloadDaemonAsync();
                var reloadSuccess = reloadResult.Success;
                var reloadMessage = reloadResult.Message ?? "服务文件创建成功，但 systemd 重新加载失败。需要管理员权限手动执行 'systemctl daemon-reload'。";

                // 获取实际的完整服务名（包含前缀，但不包含.service后缀）
                var actualServiceName = Path.GetFileNameWithoutExtension(filePath);

                return new ServiceOperationResult
                {
                    Success = reloadSuccess,
                    Message = reloadSuccess ? "服务文件创建成功" : reloadMessage,
                    OperationType = ServiceOperationType.Create,
                    ServiceName = actualServiceName,
                    Output = $"Created service file: {filePath}"
                };
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "创建服务文件时出错: {ServiceName}", serviceFile.ServiceName);
                return new ServiceOperationResult
                {
                    Success = false,
                    Message = "创建服务文件失败",
                    ErrorMessage = ex.Message,
                    OperationType = ServiceOperationType.Create,
                    ServiceName = serviceFile.ServiceName
                };
            }
        }

        /// <summary>
        /// 更新服务文件
        /// </summary>
        public async Task<ServiceOperationResult> UpdateServiceFileAsync(ServiceFileContent serviceFile)
        {
            try
            {
                var filePath = GetServiceFilePath(serviceFile.ServiceName);

                // 更新服务文件的路径（使用配置生成的路径）
                serviceFile.FilePath = filePath;

                // 验证服务文件语法
                if (!_configurationParser.ValidateServiceFileSyntax(serviceFile.Content))
                {
                    return new ServiceOperationResult
                    {
                        Success = false,
                        Message = "服务文件语法无效",
                        ErrorMessage = "Service file syntax is invalid",
                        OperationType = ServiceOperationType.Update,
                        ServiceName = serviceFile.ServiceName
                    };
                }

                // 备份原文件到单独目录
                if (FileExists(filePath))
                {
                    await BackupServiceFileAsync(filePath);
                }

                // 写入新内容
                await WriteFileAsync(filePath, serviceFile.Content);

                // 重载 systemd
                var reloadResult = await _commandExecutor.ReloadDaemonAsync();
                var reloadSuccess = reloadResult.Success;
                var reloadMessage = reloadResult.Message ?? "服务文件更新成功，但 systemd 重新加载失败。需要管理员权限手动执行 'systemctl daemon-reload'。";

                return new ServiceOperationResult
                {
                    Success = reloadSuccess,
                    Message = reloadSuccess ? "服务文件更新成功" : reloadMessage,
                    OperationType = ServiceOperationType.Update,
                    ServiceName = serviceFile.ServiceName,
                    Output = $"Updated service file: {filePath}"
                };
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "更新服务文件时出错: {ServiceName}", serviceFile.ServiceName);
                return new ServiceOperationResult
                {
                    Success = false,
                    Message = "更新服务文件失败",
                    ErrorMessage = ex.Message,
                    OperationType = ServiceOperationType.Update,
                    ServiceName = serviceFile.ServiceName
                };
            }
        }

        /// <summary>
        /// 删除服务文件
        /// </summary>
        public async Task<ServiceOperationResult> DeleteServiceFileAsync(string serviceName)
        {
            _logger.LogInformation("开始删除服务 {ServiceName}", serviceName);

            try
            {
                var filePath = GetServiceFilePath(serviceName);

                _logger.LogInformation("查找服务文件: {FilePath}", filePath);

                if (!FileExists(filePath))
                {
                    _logger.LogWarning("服务文件不存在: {FilePath}，服务名: {ServiceName}", filePath, serviceName);

                    // 尝试不带前缀的路径（兼容性处理）
                    var alternativePath = Path.Combine(_settings.ServiceDirectory, $"{serviceName}.service");
                    if (FileExists(alternativePath))
                    {
                        _logger.LogInformation("在备用路径找到服务文件: {AlternativePath}", alternativePath);
                        filePath = alternativePath;
                    }
                    else
                    {
                        _logger.LogError("服务文件未找到，尝试路径: {FilePath} 和 {AlternativePath}", filePath, alternativePath);
                        return new ServiceOperationResult
                        {
                            Success = false,
                            Message = "服务文件不存在",
                            ErrorMessage = $"服务文件未找到，尝试路径: {filePath} 或 {alternativePath}",
                            OperationType = ServiceOperationType.Delete,
                            ServiceName = serviceName
                        };
                    }
                }

                _logger.LogInformation("找到服务文件 {FilePath}，开始删除", filePath);

                // 停用并停止服务
                _logger.LogInformation("停用服务 {ActualServiceName}", serviceName);
                var disableResult = await _commandExecutor.ExecuteServiceCommandAsync(serviceName, "disable");
                if (!disableResult.Success)
                {
                    _logger.LogWarning("停用服务失败 {ActualServiceName}: {Error}", serviceName, disableResult.ErrorMessage);
                }

                _logger.LogInformation("停止服务 {ActualServiceName}", serviceName);
                var stopResult = await _commandExecutor.ExecuteServiceCommandAsync(serviceName, "stop");
                if (!stopResult.Success)
                {
                    _logger.LogWarning("停止服务失败 {ActualServiceName}: {Error}", serviceName, stopResult.ErrorMessage);
                }

                // 删除文件
                _logger.LogInformation("删除服务文件 {FilePath}", filePath);
                DeleteFile(filePath);
                _logger.LogInformation("服务文件 {FilePath} 删除成功", filePath);

                // 重载 systemd
                _logger.LogInformation("删除服务后重新加载 systemd 守护进程");
                var reloadResult = await _commandExecutor.ReloadDaemonAsync();
                var reloadSuccess = reloadResult.Success;
                var reloadMessage = reloadResult.Message ?? "服务文件删除成功，但 systemd 重新加载失败。需要管理员权限手动执行 'systemctl daemon-reload'。";

                if (reloadSuccess)
                {
                    _logger.LogInformation("systemd 守护进程重新加载成功");
                }
                else
                {
                    _logger.LogWarning("systemd 守护进程重新加载失败: {Error}", reloadResult.ErrorMessage);
                }

                var finalMessage = reloadSuccess ? "服务文件删除成功" : reloadMessage;
                _logger.LogInformation("服务删除完成 {ServiceName}: {Success}", serviceName, reloadSuccess);

                return new ServiceOperationResult
                {
                    Success = reloadSuccess,
                    Message = finalMessage,
                    OperationType = ServiceOperationType.Delete,
                    ServiceName = serviceName,
                    Output = $"Deleted service file: {filePath}"
                };
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "删除服务文件时出错 {ServiceName}", serviceName);
                return new ServiceOperationResult
                {
                    Success = false,
                    Message = "删除服务文件失败",
                    ErrorMessage = ex.Message,
                    OperationType = ServiceOperationType.Delete,
                    ServiceName = serviceName
                };
            }
        }

        /// <summary>
        /// 获取服务文件内容
        /// </summary>
        public async Task<ServiceFileContent?> GetServiceFileContentAsync(string serviceName)
        {
            _logger.LogInformation("开始读取服务配置文件 {ServiceName}", serviceName);

            try
            {
                _logger.LogDebug("处理服务名: {ServiceName}", serviceName);

                // 智能处理服务名：支持多种格式
                var possiblePaths = new List<string>();

                // 1. 原始服务名（可能已包含前缀和后缀）
                possiblePaths.Add(GetServiceFilePath(serviceName));

                // 2. 不带.service后缀的服务名
                if (serviceName.EndsWith(".service"))
                {
                    var nameWithoutSuffix = serviceName.Substring(0, serviceName.Length - 8);
                    possiblePaths.Add(GetServiceFilePath(nameWithoutSuffix));
                }

                // 3. 带前缀的服务名（如果原服务名不带前缀）
                if (!serviceName.StartsWith(_settings.ServiceNamePrefix))
                {
                    var withPrefix = $"{_settings.ServiceNamePrefix}{serviceName}";
                    possiblePaths.Add(GetServiceFilePath(withPrefix));

                    if (withPrefix.EndsWith(".service"))
                    {
                        var withPrefixWithoutSuffix = withPrefix.Substring(0, withPrefix.Length - 8);
                        possiblePaths.Add(GetServiceFilePath(withPrefixWithoutSuffix));
                    }
                }

                // 4. 标准systemd目录路径
                possiblePaths.Add($"/etc/systemd/system/{serviceName}");
                if (!serviceName.EndsWith(".service"))
                {
                    possiblePaths.Add($"/etc/systemd/system/{serviceName}.service");
                }

                _logger.LogDebug("尝试路径数量: {Count}", possiblePaths.Count);

                string? filePath = null;
                foreach (var path in possiblePaths.Distinct())
                {
                    _logger.LogDebug("检查路径: {Path}", path);
                    if (FileExists(path))
                    {
                        filePath = path;
                        _logger.LogInformation("找到服务文件: {Path}", path);
                        break;
                    }
                }

                if (string.IsNullOrEmpty(filePath))
                {
                    _logger.LogWarning("未找到服务配置文件 {ServiceName}，尝试的路径: {Paths}",
                        serviceName, string.Join(", ", possiblePaths.Distinct()));
                    return null;
                }

                _logger.LogInformation("开始读取文件内容: {Path}", filePath);
                var content = await ReadFileAsync(filePath);
                var fileInfo = new FileInfo(filePath);

                _logger.LogDebug("文件读取成功，大小: {Size} bytes", content.Length);

                return new ServiceFileContent
                {
                    ServiceName = serviceName,
                    Content = content,
                    FilePath = filePath,
                    IsNew = false,
                    LastModified = fileInfo.LastWriteTimeUtc,
                    Configuration = _configurationParser.ParseServiceConfiguration(content)
                };
            }
            catch (UnauthorizedAccessException ex)
            {
                _logger.LogWarning(ex, "无权限访问服务配置文件 {ServiceName}", serviceName);
                return null;
            }
            catch (IOException ex)
            {
                _logger.LogWarning(ex, "读取服务配置文件时发生IO错误 {ServiceName}", serviceName);
                return null;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "读取服务文件时出错 {ServiceName}", serviceName);
                return null;
            }
        }

        /// <summary>
        /// 验证服务文件内容
        /// </summary>
        public Task<ServiceOperationResult> ValidateServiceFileAsync(string content)
        {
            try
            {
                var isValid = _configurationParser.ValidateServiceFileSyntax(content);

                return Task.FromResult(new ServiceOperationResult
                {
                    Success = isValid,
                    Message = isValid ? "服务文件语法有效" : "服务文件语法无效",
                    OperationType = ServiceOperationType.Status,
                    ServiceName = "validation"
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "验证服务文件时出错");
                return Task.FromResult(new ServiceOperationResult
                {
                    Success = false,
                    Message = "验证服务文件失败",
                    ErrorMessage = ex.Message,
                    OperationType = ServiceOperationType.Status,
                    ServiceName = "validation"
                });
            }
        }

        #region 可重写方法（用于测试）

        /// <summary>
        /// 检查文件是否存在
        /// </summary>
        protected virtual bool FileExists(string path)
        {
            return File.Exists(path);
        }

        /// <summary>
        /// 写入文件
        /// </summary>
        protected virtual Task WriteFileAsync(string path, string content)
        {
            return File.WriteAllTextAsync(path, content);
        }

        /// <summary>
        /// 读取文件
        /// </summary>
        protected virtual Task<string> ReadFileAsync(string path)
        {
            return File.ReadAllTextAsync(path);
        }

        /// <summary>
        /// 删除文件
        /// </summary>
        protected virtual void DeleteFile(string path)
        {
            File.Delete(path);
        }

        #endregion

        #region Private Methods

        /// <summary>
        /// 获取服务文件路径
        /// </summary>
        private string GetServiceFilePath(string serviceName)
        {
            // 智能处理服务名：如果已经有前缀或后缀，避免重复
            var fileName = serviceName;

            // 确保以 .service 结尾
            if (!fileName.EndsWith(".service"))
            {
                fileName += ".service";
            }

            // 确保有前缀（但如果已经有了就不再添加）
            if (!fileName.StartsWith(_settings.ServiceNamePrefix))
            {
                fileName = $"{_settings.ServiceNamePrefix}{fileName}";
            }

            return Path.Combine(_settings.ServiceDirectory, fileName);
        }

        /// <summary>
        /// 备份服务文件到单独目录，最多保留5个备份
        /// </summary>
        private async Task BackupServiceFileAsync(string filePath)
        {
            try
            {
                var fileName = Path.GetFileName(filePath);
                var backupDir = Path.Combine(_settings.ServiceDirectory, $"{_settings.ServiceNamePrefix}backup");

                // 确保备份目录存在
                if (!Directory.Exists(backupDir))
                {
                    Directory.CreateDirectory(backupDir);
                    _logger.LogInformation("创建备份目录: {BackupDir}", backupDir);
                }

                // 生成备份文件名：原文件名_yyyyMMddHHmmss
                var timestamp = DateTime.Now.ToString("yyyyMMddHHmmss");
                var backupFileName = $"{Path.GetFileNameWithoutExtension(fileName)}_{timestamp}{Path.GetExtension(fileName)}";
                var backupPath = Path.Combine(backupDir, backupFileName);

                // 复制原文件到备份目录
                var originalContent = await ReadFileAsync(filePath);
                await WriteFileAsync(backupPath, originalContent);

                _logger.LogInformation("服务文件已备份到: {BackupPath}", backupPath);

                // 清理旧备份，保留最多5个
                CleanupOldBackups(backupDir, fileName);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "备份服务文件时出错: {FilePath}", filePath);
                // 备份失败不应该阻止主要操作，所以这里只记录错误
            }
        }

        /// <summary>
        /// 清理旧备份文件，每个原文件最多保留5个备份
        /// </summary>
        private void CleanupOldBackups(string backupDir, string originalFileName)
        {
            try
            {
                var baseName = Path.GetFileNameWithoutExtension(originalFileName);
                var extension = Path.GetExtension(originalFileName);

                // 查找所有匹配的备份文件
                var backupPattern = $"{baseName}_*{extension}";
                var backupFiles = Directory.GetFiles(backupDir, backupPattern)
                    .Select(path => new FileInfo(path))
                    .OrderByDescending(f => f.Name) // 按文件名排序（包含时间戳）
                    .ToList();

                // 如果备份文件超过5个，删除最旧的
                if (backupFiles.Count > 5)
                {
                    var filesToDelete = backupFiles.Skip(5);
                    foreach (var file in filesToDelete)
                    {
                        File.Delete(file.FullName);
                        _logger.LogDebug("删除旧备份文件: {FilePath}", file.FullName);
                    }

                    _logger.LogInformation("清理了 {Count} 个旧备份文件", filesToDelete.Count());
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "清理旧备份文件时出错: {BackupDir}", backupDir);
                // 清理失败不应该阻止主要操作
            }
        }

        #endregion
    }
}