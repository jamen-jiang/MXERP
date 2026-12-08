using Mapster;
using Microsoft.EntityFrameworkCore;
using MXERP.Application.CommandLogs.Queries;
using MXERP.Domain.CommandLogs;
using MXERP.Domain.OperationLogs;
using Snow.Application.Dtos;
using Snow.DependencyInjection;
using Snow.Domain.Repositories;
using MXERP.Infrastructure.EFCore;

namespace MXERP.Infrastructure.CommandLogs;

/// <summary>
/// 命令日志查询服务实现: 对应 Java 侧 CommandLogQueryServiceImpl + CommandLogQueryMapper.xml
/// <para>Java 的 XML 是 CommandLog LEFT JOIN OperationLog ON TraceId(取接口模块/名称/地址), C# 用 join ... into + DefaultIfEmpty 表达同一语义。</para>
/// <para>Java 的 XML 里手写 AND IsDeleted = 0, C# 由全局软删过滤器负责, 这里不再重复。</para>
/// <para>大字段(Request/Response/ErrorMessage/Exception)列表查询不返回内容, 只算 Has* 标记(对应 Java 的
/// <c>CASE WHEN ... IS NOT NULL AND LEN(...) &gt; 0 THEN 1 ELSE 0 END</c>); 详情查询才带原值。
/// 两套规则分别写在 <see cref="MXERP.Application.CommandLogs.CommandLogMappingProfile"/> 的 <c>CommandLogJoinShape</c> / <c>CommandLogPageShape</c> 上。</para>
/// <para>过滤与分页用 Snow 的 <c>WhereIf</c> / <c>PageBy</c> 扩展(命名空间 <c>System.Linq</c>)。</para>
/// </summary>
[ScopedService]
public class CommandLogQueryService : ICommandLogQueryService
{
    private readonly MXERPReadOnlyDbContext _context;

    /// <summary>
    /// 构造器
    /// </summary>
    public CommandLogQueryService(MXERPReadOnlyDbContext context)
    {
        _context = context;
    }

    /// <inheritdoc />
    public async Task<CommandLogDto?> GetByIdAsync(long id, CancellationToken cancellationToken = default)
    {
        IQueryable<CommandLog> commandLogs = _context.CommandLog;
        IQueryable<OperationLog> operationLogs = _context.OperationLog;

        return await BuildQuery(commandLogs, operationLogs)
            .Where(x => x.CommandLog.Id == id)
            .ProjectToType<CommandLogDto>()
            .FirstOrDefaultAsync(cancellationToken);
    }

    /// <inheritdoc />
    public async Task<PagedResultDto<CommandLogDto>> GetPageAsync(GetPageCommandLogsQuery query, CancellationToken cancellationToken = default)
    {
        IQueryable<CommandLog> commandLogs = _context.CommandLog;
        IQueryable<OperationLog> operationLogs = _context.OperationLog;

        // 过滤条件与 Java 侧 Mapper 一一对应: traceId/isSuccess 等值, 文本模糊; apiModule/apiName 走 OperationLog 关联
        IQueryable<CommandLogPageShape> queryable = BuildPageQuery(commandLogs, operationLogs)
            .WhereIf(!query.TraceId.IsNullOrWhiteSpace(), x => x.CommandLog.TraceId == query.TraceId)
            .WhereIf(!query.UserName.IsNullOrWhiteSpace(), x => x.CommandLog.UserName!.Contains(query.UserName!))
            .WhereIf(!query.ApiModule.IsNullOrWhiteSpace(), x => x.OperationLog != null && x.OperationLog.ApiModule.Contains(query.ApiModule!))
            .WhereIf(!query.ApiName.IsNullOrWhiteSpace(), x => x.OperationLog != null && x.OperationLog.ApiName.Contains(query.ApiName!))
            .WhereIf(!query.Name.IsNullOrWhiteSpace(), x => x.CommandLog.Name.Contains(query.Name!))
            .WhereIf(!query.TypeName.IsNullOrWhiteSpace(), x => x.CommandLog.TypeName.Contains(query.TypeName!))
            .WhereIf(query.StartedTime is not null, x => x.CommandLog.StartedTime >= query.StartedTime!.Value)
            .WhereIf(query.EndedTime is not null, x => x.CommandLog.StartedTime <= query.EndedTime!.Value)
            .WhereIf(query.IsSuccess is not null, x => x.CommandLog.IsSuccess == query.IsSuccess!.Value);

        // 总数要在分页之前取
        int totalCount = await queryable.CountAsync(cancellationToken);

        // 排序与 Java 侧一致: ORDER BY cl.StartedOn DESC
        List<CommandLogDto> list = await queryable
            .OrderByDescending(x => x.CommandLog.StartedTime)
            .PageBy(query)
            .ProjectToType<CommandLogDto>()
            .ToListAsync(cancellationToken);

        return new PagedResultDto<CommandLogDto>(totalCount, list);
    }

    /// <summary>
    /// 详情形状: 命令日志左连接操作日志(带大字段原值)
    /// </summary>
    private static IQueryable<CommandLogJoinShape> BuildQuery(IQueryable<CommandLog> commandLogs, IQueryable<OperationLog> operationLogs)
    {
        return from commandLog in commandLogs
               join operationLog in operationLogs on commandLog.TraceId equals operationLog.TraceId into operationLogJoin
               from operationLog in operationLogJoin.DefaultIfEmpty()
               select new CommandLogJoinShape
               {
                   CommandLog = commandLog,
                   OperationLog = operationLog,
               };
    }

    /// <summary>
    /// 分页形状: 同上, 但映射时不带大字段内容, 只算 Has* 标记
    /// </summary>
    private static IQueryable<CommandLogPageShape> BuildPageQuery(IQueryable<CommandLog> commandLogs, IQueryable<OperationLog> operationLogs)
    {
        return from commandLog in commandLogs
               join operationLog in operationLogs on commandLog.TraceId equals operationLog.TraceId into operationLogJoin
               from operationLog in operationLogJoin.DefaultIfEmpty()
               select new CommandLogPageShape
               {
                   CommandLog = commandLog,
                   OperationLog = operationLog,
               };
    }
}