using System.Text.RegularExpressions;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using MXERP.Infrastructure.Config;
using MXERP.Infrastructure.EFCore;
using Snow.DependencyInjection;
using Snow.EntityFrameworkCore;

namespace MXERP.Infrastructure.Jobs;

/// <summary>
/// 日志清理任务: 每月 1 号凌晨 2 点, 清理 N 个月前的日志(对应 Java 侧 LogCleanupJob)
/// </summary>
/// <remarks>
/// <para>按表分批删除(每批 10000 条), 避免一次性删太多导致锁表; 单表失败不影响其他表。</para>
/// <para>表名与时间列来自配置(自己维护), 这里仍做标识符校验, 防止配置写错拼出非法 SQL。</para>
/// <para>由 Application 的 JobExecutor 通过 DI 动态解析并调用 CleanupAsync。</para>
/// </remarks>
[ScopedService]
public sealed class LogCleanupJob
{
    /// <summary>
    /// 每批删除条数(避免一次性删太多导致锁表)
    /// </summary>
    private const int BatchSize = 10000;

    /// <summary>
    /// 合法的表名/列名: 字母或下划线开头, 只含字母 数字 下划线
    /// </summary>
    private static readonly Regex IdentifierRegex = new("^[A-Za-z_][A-Za-z0-9_]*$", RegexOptions.Compiled);

        private readonly Snow.Uow.IUnitOfWorkManager _unitOfWorkManager;
    private readonly IServiceProvider _serviceProvider;

    /// <summary>
    /// 当前数据库上下文（优先取工作单元上下文，无工作单元时解析作用域上下文）。
    /// </summary>
    private MXERPDbContext DbContext =>
        _unitOfWorkManager.Current is not null
            ? ((IDbContextProvider<MXERPDbContext>)_serviceProvider.GetService(
                typeof(IDbContextProvider<MXERPDbContext>))!).GetDbContext()
            : (MXERPDbContext)_serviceProvider.GetService(typeof(MXERPDbContext))!;
    private readonly IOptions<LogCleanupOptions> _options;
    private readonly ILogger<LogCleanupJob> _logger;

    /// <summary>
    /// 构造器
    /// </summary>
        /// <param name="unitOfWorkManager">工作单元管理器</param>
    /// <param name="serviceProvider">服务提供器</param>
    /// <param name="options">日志清理配置</param>
    /// <param name="logger">日志</param>
    public LogCleanupJob(Snow.Uow.IUnitOfWorkManager unitOfWorkManager, IServiceProvider serviceProvider, IOptions<LogCleanupOptions> options, ILogger<LogCleanupJob> logger)
    {
                _unitOfWorkManager = unitOfWorkManager;
        _serviceProvider = serviceProvider;
        _options = options;
        _logger = logger;
    }

    /// <summary>
    /// 清理日志: cutoff = 本月 1 号往前推 RetentionMonths 个月
    /// </summary>
    /// <remarks>
    /// 例: 2026-10-01 执行, RetentionMonths=2 → cutoff = 2026-08-01, 删除 8 月 1 号之前的数据。
    /// </remarks>
    public async Task CleanupAsync()
    {
        LogCleanupOptions options = _options.Value;
        DateTime today = DateTime.Today;
        var cutoff = new DateTime(today.Year, today.Month, 1).AddMonths(-options.RetentionMonths);

        _logger.LogInformation("[日志清理] 开始, 将删除 {Cutoff:yyyy-MM-dd} 之前的数据", cutoff);

        int total = 0;
        foreach (LogCleanupTableOptions table in options.Tables)
        {
            if (table.Name.IsNullOrWhiteSpace()
                || table.TimeColumn.IsNullOrWhiteSpace()
                || !IdentifierRegex.IsMatch(table.Name)
                || !IdentifierRegex.IsMatch(table.TimeColumn))
            {
                _logger.LogWarning("[日志清理] 表名或时间列不合法, 已跳过: {Name}.{TimeColumn}", table.Name, table.TimeColumn);
                continue;
            }

            try
            {
                int deleted = await CleanupTableAsync(table.Name, table.TimeColumn, cutoff);
                total += deleted;
                _logger.LogInformation("[日志清理] {Table} 删除 {Deleted} 条", table.Name, deleted);
            }
            catch (Exception exception)
            {
                _logger.LogError(exception, "[日志清理] {Table} 清理失败", table.Name);
            }
        }

        _logger.LogInformation("[日志清理] 完成, 共删除 {Total} 条", total);
    }

    /// <summary>
    /// 清理单张表: 分批删除, 避免长事务锁表
    /// </summary>
    /// <param name="table">表名</param>
    /// <param name="timeColumn">时间列名</param>
    /// <param name="cutoff">截止时间</param>
    /// <returns>删除的总行数</returns>
    private async Task<int> CleanupTableAsync(string table, string timeColumn, DateTime cutoff)
    {
        MXERPDbContext dbContext = DbContext;
        string sql = $"DELETE TOP ({BatchSize}) FROM [{table}] WHERE [{timeColumn}] < {{0}}";

        int total = 0;
        int deleted;
        do
        {
            deleted = await dbContext.Database.ExecuteSqlRawAsync(sql, cutoff);
            total += deleted;
        }
        while (deleted > 0);

        return total;
    }
}
