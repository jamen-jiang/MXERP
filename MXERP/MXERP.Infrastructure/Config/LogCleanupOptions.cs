namespace MXERP.Infrastructure.Config;

/// <summary>
/// 日志清理配置(对应 Java 侧 mxerp.log-cleanup)
/// </summary>
public sealed class LogCleanupOptions
{
    /// <summary>
    /// 保留月数(2 = 保留当月和上月, 删除上上月及更早)
    /// </summary>
    public int RetentionMonths { get; set; } = 2;

    /// <summary>
    /// 要清理的日志表(各表的时间列不同)
    /// </summary>
    public List<LogCleanupTableOptions> Tables { get; set; } = [];
}

/// <summary>
/// 单张日志表的清理配置
/// </summary>
public sealed class LogCleanupTableOptions
{
    /// <summary>
    /// 表名
    /// </summary>
    public string Name { get; set; } = string.Empty;

    /// <summary>
    /// 时间列名
    /// </summary>
    public string TimeColumn { get; set; } = string.Empty;
}
