using Mapster;
using Microsoft.EntityFrameworkCore;
using MXERP.Application.SystemLogs.Queries;
using MXERP.Domain.SystemLogs;
using Snow.Application.Dtos;
using Snow.DependencyInjection;
using Snow.Domain.Repositories;

namespace MXERP.Infrastructure.SystemLogs;

/// <summary>
/// 系统日志查询服务实现: 对应 Java 侧 SystemLogQueryServiceImpl + SystemLogQueryMapper.xml
/// <para>Java 的 XML 只有单表 SystemLog, 没有 JOIN, 也没有 IsDeleted 条件(该表不参与软删)。</para>
/// <para>过滤与分页用 Snow 的 <c>WhereIf</c> / <c>PageBy</c> 扩展(命名空间 <c>System.Linq</c>)。</para>
/// </summary>
[Dependency(ServiceLifetime.Scoped)]
public class SystemLogQueryService : ISystemLogQueryService
{
    private readonly IReadOnlyRepository<SystemLog> _systemLogRepository;

    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="systemLogRepository">系统日志仓储: 查询侧只依赖只读契约, 拿不到写方法</param>
    public SystemLogQueryService(IReadOnlyRepository<SystemLog> systemLogRepository)
    {
        _systemLogRepository = systemLogRepository;
    }

    /// <inheritdoc />
    public async Task<PagedResultDto<SystemLogDto>> GetPageAsync(GetPageSystemLogsQuery query, CancellationToken cancellationToken = default)
    {
        IQueryable<SystemLog> queryable = (await _systemLogRepository.GetQueryableAsync())
            .WhereIf(!query.Level.IsNullOrWhiteSpace(), x => x.Level!.Contains(query.Level!))
            .WhereIf(query.TimeStampStart is not null, x => x.TimeStamp >= query.TimeStampStart!.Value)
            .WhereIf(query.TimeStampEnd is not null, x => x.TimeStamp <= query.TimeStampEnd!.Value);

        // 总数要在分页之前取
        int totalCount = await queryable.CountAsync(cancellationToken);

        // 排序与 Java 侧一致: ORDER BY l.TimeStamp DESC
        List<SystemLogDto> list = await queryable
            .OrderByDescending(x => x.TimeStamp)
            .PageBy(query)
            .ProjectToType<SystemLogDto>()
            .ToListAsync(cancellationToken);

        return new PagedResultDto<SystemLogDto>(totalCount, list);
    }
}
