using Mapster;
using Microsoft.EntityFrameworkCore;
using MXERP.Application.ExternalOrderLogs.Queries;
using MXERP.Domain.ExternalOrderLogs;
using Snow.Application.Dtos;
using Snow.DependencyInjection;
using Snow.Domain.Repositories;

namespace MXERP.Infrastructure.ExternalOrderLogs;

/// <summary>
/// 外部订单日志查询服务实现: 对应 Java 侧 ExternalOrderLogQueryServiceImpl + ExternalOrderLogQueryMapper.xml
/// <para>Java 的 XML 里手写 AND IsDeleted = 0, C# 由全局软删过滤器负责, 这里不再重复。</para>
/// <para>过滤条件与 Java 侧一一对应: type 与 isSuccess 等值, 其余文本模糊; startedOn 是下界、endedOn 是上界(都作用在 StartedOn 上)。</para>
/// <para>投影用 Mapster 的 <c>ProjectToType</c>: 成员按名称自动对齐(含基类 UserId/UserName/StartedOn/EndedOn/ElapsedMilliseconds/
/// Request/Response/IsSuccess/ErrorMessage/Exception), 不手写映射。过滤与分页用 Snow 的 <c>WhereIf</c> / <c>PageBy</c> 扩展。</para>
/// </summary>
[ScopedService]
public class ExternalOrderLogQueryService : IExternalOrderLogQueryService
{
    private readonly IReadOnlyRepository<ExternalOrderLog> _repository;

    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="repository">外部订单日志仓储: 查询侧只依赖只读契约, 拿不到写方法</param>
    public ExternalOrderLogQueryService(IReadOnlyRepository<ExternalOrderLog> repository)
    {
        _repository = repository;
    }

    /// <inheritdoc />
    public async Task<PagedResultDto<ExternalOrderLogDto>> GetPageAsync(GetPageExternalOrderLogsQuery query, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(query);

        IQueryable<ExternalOrderLog> queryable = await _repository.GetQueryableAsync();

        // WhereIf: 条件不成立时原样返回, 避免为每个可选过滤写一个分支
        queryable = queryable
            .WhereIf(!query.Type.IsNullOrWhiteSpace(), x => x.Type == query.Type)
            .WhereIf(!query.UserName.IsNullOrWhiteSpace(), x => x.UserName!.Contains(query.UserName!))
            .WhereIf(!query.HKNumber.IsNullOrWhiteSpace(), x => x.HKNumber!.Contains(query.HKNumber!))
            .WhereIf(!query.DocumentaryBarCode.IsNullOrWhiteSpace(), x => x.DocumentaryBarCode!.Contains(query.DocumentaryBarCode!))
            .WhereIf(!query.CustomerOrderNumber.IsNullOrWhiteSpace(), x => x.CustomerOrderNumber.Contains(query.CustomerOrderNumber!))
            .WhereIf(!query.CustomerPONumber.IsNullOrWhiteSpace(), x => x.CustomerPONumber!.Contains(query.CustomerPONumber!))
            .WhereIf(!query.OrderRef.IsNullOrWhiteSpace(), x => x.OrderRef!.Contains(query.OrderRef!))
            .WhereIf(!query.CustomerSerialNumber.IsNullOrWhiteSpace(), x => x.CustomerSerialNumber!.Contains(query.CustomerSerialNumber!))
            .WhereIf(query.StartedOn is not null, x => x.StartedOn >= query.StartedOn!.Value)
            .WhereIf(query.EndedOn is not null, x => x.StartedOn <= query.EndedOn!.Value)
            .WhereIf(query.IsSuccess is not null, x => x.IsSuccess == query.IsSuccess!.Value);

        // 总数要在分页之前取
        int totalCount = await queryable.CountAsync(cancellationToken);

        // 排序与 Java 侧一致: ORDER BY l.StartedOn DESC
        List<ExternalOrderLogDto> list = await queryable
            .OrderByDescending(x => x.StartedOn)
            .PageBy(query)
            .ProjectToType<ExternalOrderLogDto>()
            .ToListAsync(cancellationToken);

        return new PagedResultDto<ExternalOrderLogDto>(totalCount, list);
    }
}
