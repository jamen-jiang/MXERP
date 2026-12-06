using Mapster;
using Microsoft.EntityFrameworkCore;
using MXERP.Application.OperationLogs.Queries;
using MXERP.Domain.OperationLogs;
using Snow.Application.Dtos;
using Snow.DependencyInjection;
using Snow.Domain.Repositories;

namespace MXERP.Infrastructure.OperationLogs;

/// <summary>
/// 操作日志查询服务实现: 对应 Java 侧 OperationLogQueryServiceImpl + OperationLogQueryMapper.xml
/// <para>Java 的 XML 只有单表 OperationLog, 没有 JOIN; 软删条件 AND IsDeleted = 0 由全局过滤器负责, 这里不再重复。</para>
/// <para>大字段(Request / Response / ErrorMessage / Exception)分页查询不返回内容, 只算 Has* 标记
/// (对应 Java 的 <c>CASE WHEN ... IS NOT NULL AND LEN(...) &gt; 0 THEN 1 ELSE 0 END</c>); 详情查询才带原值。
/// 两套规则分别写在 <see cref="MXERP.Application.OperationLogs.OperationLogMappingProfile"/> 的
/// <c>OperationLogPageShape</c> / <c>OperationLogDetailShape</c> 上。</para>
/// <para>过滤与分页用 Snow 的 <c>WhereIf</c> / <c>PageBy</c> 扩展(命名空间 <c>System.Linq</c>)。</para>
/// </summary>
[Dependency(ServiceLifetime.Scoped)]
public class OperationLogQueryService : IOperationLogQueryService
{
    private readonly IReadOnlyRepository<OperationLog> _operationLogRepository;

    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="operationLogRepository">操作日志仓储: 查询侧只依赖只读契约, 拿不到写方法</param>
    public OperationLogQueryService(IReadOnlyRepository<OperationLog> operationLogRepository)
    {
        _operationLogRepository = operationLogRepository;
    }

    /// <inheritdoc />
    public async Task<OperationLogDto?> GetByIdAsync(long id, CancellationToken cancellationToken = default)
    {
        IQueryable<OperationLog> operationLogs = await _operationLogRepository.GetQueryableAsync();

        return await BuildDetailQuery(operationLogs)
            .Where(x => x.OperationLog.Id == id)
            .ProjectToType<OperationLogDto>()
            .FirstOrDefaultAsync(cancellationToken);
    }

    /// <inheritdoc />
    public async Task<PagedResultDto<OperationLogDto>> GetPageAsync(GetPageOperationLogsQuery query, CancellationToken cancellationToken = default)
    {
        IQueryable<OperationLog> operationLogs = await _operationLogRepository.GetQueryableAsync();

        // 过滤条件与 Java 侧 Mapper 一一对应: traceId / isSuccess 等值, userName / apiModule / apiName 模糊
        IQueryable<OperationLogPageShape> queryable = BuildPageQuery(operationLogs)
            .WhereIf(!query.TraceId.IsNullOrWhiteSpace(), x => x.OperationLog.TraceId == query.TraceId)
            .WhereIf(!query.UserName.IsNullOrWhiteSpace(), x => x.OperationLog.UserName != null && x.OperationLog.UserName.Contains(query.UserName!))
            .WhereIf(!query.ApiModule.IsNullOrWhiteSpace(), x => x.OperationLog.ApiModule.Contains(query.ApiModule!))
            .WhereIf(!query.ApiName.IsNullOrWhiteSpace(), x => x.OperationLog.ApiName.Contains(query.ApiName!))
            .WhereIf(query.StartedTime is not null, x => x.OperationLog.StartedTime >= query.StartedTime!.Value)
            .WhereIf(query.EndedTime is not null, x => x.OperationLog.StartedTime <= query.EndedTime!.Value)
            .WhereIf(query.IsSuccess is not null, x => x.OperationLog.IsSuccess == query.IsSuccess!.Value);

        // 总数要在分页之前取
        int totalCount = await queryable.CountAsync(cancellationToken);

        // 排序与 Java 侧一致: ORDER BY StartedOn DESC
        List<OperationLogDto> list = await queryable
            .OrderByDescending(x => x.OperationLog.StartedTime)
            .PageBy(query)
            .ProjectToType<OperationLogDto>()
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

    /// <summary>
    /// 分页形状: 同上, 但映射时不带大字段内容, 只算 Has* 标记
    /// </summary>
    private static IQueryable<OperationLogPageShape> BuildPageQuery(IQueryable<OperationLog> operationLogs)
    {
        return operationLogs.Select(operationLog => new OperationLogPageShape
        {
            OperationLog = operationLog,
        });
    }
}

