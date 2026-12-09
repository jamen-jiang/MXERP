using Mapster;
using Microsoft.EntityFrameworkCore;
using MXERP.Application.OperationLogs.Queries;
using MXERP.Domain.OperationLogs;
using Snow.Application.Dtos;
using Snow.DependencyInjection;
using Snow.Domain.Repositories;
using MXERP.Infrastructure.EFCore;

namespace MXERP.Infrastructure.OperationLogs;

/// <summary>
/// 操作日志查询服务实现: 对应 Java 侧 OperationLogQueryServiceImpl + OperationLogQueryMapper.xml
/// <para>Java 的 XML 只有单表 OperationLog, 没有 JOIN; 软删条件 AND IsDeleted = 0 由全局过滤器负责, 这里不再重复。</para>
/// <para>大字段(Request / Response / ErrorMessage / Exception)分页查询不返回内容, 只算 Has* 标记
/// (对应 Java 的 <c>CASE WHEN ... IS NOT NULL AND LEN(...) &gt; 0 THEN 1 ELSE 0 END</c>); 详情查询才带原值。
/// 详情映射写在 <see cref="MXERP.Application.OperationLogs.OperationLogMappingProfile"/> 的
/// <c>OperationLogDetailShape</c> 上; 分页由本服务基于 Fork 配置投影, 忽略大字段内容。</para>
/// <para>过滤与分页用 Snow 的 <c>WhereIf</c> / <c>PageBy</c> 扩展(命名空间 <c>System.Linq</c>)。</para>
/// </summary>
[ScopedService]
public class OperationLogQueryService : IOperationLogQueryService
{
    private readonly MXERPReadOnlyDbContext _context;

    /// <summary>
    /// 分页投影配置: 继承全局 <see cref="TypeAdapterConfig.GlobalSettings"/> 的 OperationLog -> OperationLogDto 映射,
    /// 忽略大字段内容, 只保留 Has* 标记。
    /// </summary>
    private readonly TypeAdapterConfig _mapsterConfig = TypeAdapterConfig.GlobalSettings.Fork(fork =>
    {
        fork.ForType<OperationLog, OperationLogDto>()
            .Ignore(dest => dest.Request)
            .Ignore(dest => dest.Response)
            .Ignore(dest => dest.ErrorMessage)
            .Ignore(dest => dest.Exception);
    });

    /// <summary>
    /// 构造器
    /// </summary>
    public OperationLogQueryService(MXERPReadOnlyDbContext context)
    {
        _context = context;
    }

    /// <inheritdoc />
    public async Task<OperationLogDto?> GetByIdAsync(long id, CancellationToken cancellationToken = default)
    {
        IQueryable<OperationLog> operationLogs = _context.OperationLog;

        return await BuildDetailQuery(operationLogs)
            .Where(x => x.OperationLog.Id == id)
            .ProjectToType<OperationLogDto>()
            .FirstOrDefaultAsync(cancellationToken);
    }

    /// <inheritdoc />
    public async Task<PagedResultDto<OperationLogDto>> GetPageAsync(GetPageOperationLogsQuery query, CancellationToken cancellationToken = default)
    {
        IQueryable<OperationLog> queryable = _context.OperationLog
            .WhereIf(!query.TraceId.IsNullOrWhiteSpace(), x => x.TraceId == query.TraceId)
            .WhereIf(!query.UserName.IsNullOrWhiteSpace(), x => x.UserName != null && x.UserName.Contains(query.UserName!))
            .WhereIf(!query.ApiModule.IsNullOrWhiteSpace(), x => x.ApiModule.Contains(query.ApiModule!))
            .WhereIf(!query.ApiName.IsNullOrWhiteSpace(), x => x.ApiName.Contains(query.ApiName!))
            .WhereIf(query.StartedTime is not null, x => x.StartedTime >= query.StartedTime!.Value)
            .WhereIf(query.EndedTime is not null, x => x.StartedTime <= query.EndedTime!.Value)
            .WhereIf(query.IsSuccess is not null, x => x.IsSuccess == query.IsSuccess!.Value);

        // 总数要在分页之前取
        int totalCount = await queryable.CountAsync(cancellationToken);

        // 排序与 Java 侧一致: ORDER BY StartedOn DESC; 分页投影忽略大字段内容
        List<OperationLogDto> list = await queryable
            .OrderByDescending(x => x.StartedTime)
            .PageBy(query)
            .ProjectToType<OperationLogDto>(_mapsterConfig)
            .ToListAsync(cancellationToken);

        return new PagedResultDto<OperationLogDto>(totalCount, list);
    }

    /// <summary>
    /// 详情形状: 单表投影, 带大字段原值
    /// </summary>
    private static IQueryable<OperationLogDetailShape> BuildDetailQuery(IQueryable<OperationLog> operationLogs)
    {
        return operationLogs.Select(operationLog => new OperationLogDetailShape
        {
            OperationLog = operationLog,
        });
    }

}