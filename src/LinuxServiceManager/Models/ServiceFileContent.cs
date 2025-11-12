using System.ComponentModel.DataAnnotations;

namespace LinuxServiceManager.Models
{
    /// <summary>
    /// 服务文件内容模型
    /// </summary>
    public class ServiceFileContent
    {
        /// <summary>
        /// 服务名称
        /// </summary>
        [Required(ErrorMessage = "服务名称不能为空")]
        [RegularExpression(@"^[a-zA-Z0-9_-]+$", ErrorMessage = "服务名称只能包含字母、数字、下划线和连字符")]
        public string ServiceName { get; set; } = string.Empty;

        /// <summary>
        /// 文件内容
        /// </summary>
        public string Content { get; set; } = string.Empty;

        /// <summary>
        /// 文件路径
        /// </summary>
        public string FilePath { get; set; } = string.Empty;

        /// <summary>
        /// 是否为新文件
        /// </summary>
        public bool IsNew { get; set; }

        /// <summary>
        /// 最后修改时间
        /// </summary>
        public DateTime? LastModified { get; set; }

        /// <summary>
        /// 配置节信息
        /// </summary>
        public ServiceConfiguration Configuration { get; set; } = new ServiceConfiguration();
    }

    /// <summary>
    /// 服务配置信息
    /// </summary>
    public class ServiceConfiguration
    {
        /// <summary>
        /// [Unit] 节配置
        /// </summary>
        public UnitSection Unit { get; set; } = new UnitSection();

        /// <summary>
        /// [Service] 节配置
        /// </summary>
        public ServiceSection Service { get; set; } = new ServiceSection();

        /// <summary>
        /// [Install] 节配置
        /// </summary>
        public InstallSection Install { get; set; } = new InstallSection();
    }

    /// <summary>
    /// [Unit] 节配置
    /// </summary>
    public class UnitSection
    {
        [Required(ErrorMessage = "服务描述不能为空")]
        public string Description { get; set; } = string.Empty;
        public string[] After { get; set; } = Array.Empty<string>();
        public string[] Requires { get; set; } = Array.Empty<string>();
        public string[] Wants { get; set; } = Array.Empty<string>();
    }

    /// <summary>
    /// [Service] 节配置
    /// </summary>
    public class ServiceSection
    {
        public string Type { get; set; } = "simple";
        public string User { get; set; } = string.Empty;
        public string Group { get; set; } = string.Empty;
        public string WorkingDirectory { get; set; } = string.Empty;
        [Required(ErrorMessage = "启动命令不能为空")]
        public string ExecStart { get; set; } = string.Empty;
        public string ExecStop { get; set; } = string.Empty;
        public string Restart { get; set; } = "no";
        public string RestartSec { get; set; } = "0";
        public string[] Environment { get; set; } = Array.Empty<string>();
    }

    /// <summary>
    /// [Install] 节配置
    /// </summary>
    public class InstallSection
    {
        public string[] WantedBy { get; set; } = Array.Empty<string>();
        public string[] RequiredBy { get; set; } = Array.Empty<string>();
        public string[] Also { get; set; } = Array.Empty<string>();
    }
}