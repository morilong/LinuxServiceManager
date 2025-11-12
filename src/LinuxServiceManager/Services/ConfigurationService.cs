using LinuxServiceManager.Configuration;
using Microsoft.Extensions.Options;

namespace LinuxServiceManager.Services
{
    /// <summary>
    /// 配置服务，提供统一的应用程序配置访问
    /// </summary>
    public class ConfigurationService
    {
        private readonly ApplicationSettings _appSettings;

        public ConfigurationService(IOptions<ApplicationSettings> appSettings)
        {
            _appSettings = appSettings.Value;
        }

        /// <summary>
        /// 获取网站标题
        /// </summary>
        public string SiteTitle => _appSettings.SiteTitle;

        /// <summary>
        /// 获取网站描述
        /// </summary>
        public string SiteDescription => _appSettings.SiteDescription;

        /// <summary>
        /// 获取带页面标题的完整标题
        /// </summary>
        /// <param name="pageTitle">页面标题</param>
        /// <returns>完整标题</returns>
        public string GetFullTitle(string? pageTitle = null)
        {
            if (string.IsNullOrEmpty(pageTitle))
            {
                return SiteTitle;
            }
            return $"{pageTitle} - {SiteTitle}";
        }
    }
}