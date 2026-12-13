using Mapster;
using Microsoft.EntityFrameworkCore;
using MXERP.Application.ExpressOrderItems.Queries;
using MXERP.Application.Views;
using Snow.Application.Dtos;
using Snow.DependencyInjection;
using MXERP.Infrastructure.EFCore;

namespace MXERP.Infrastructure.ExpressOrderItems;

/// <summary>
/// 快递单项查询服务实现: 对应 Java 侧 ExpressOrderItemQueryServiceImpl + ExpressOrderItemViewQueryMapper.xml
/// <para>直接查询 <c>MXERPReadOnlyDbContext.ExpressOrderItemSummary</c>, 由 <see cref="MXERP.Application.ExpressOrderItems.ExpressOrderItemRegister"/> 摊平成 DTO。</para>
/// <para>过滤与分页用 Snow 的 <c>WhereIf</c> / <c>PageBy</c> 扩展(命名空间 <c>System.Linq</c>)。</para>
/// </summary>
[ScopedService]
public class ExpressOrderItemQueryService : IExpressOrderItemQueryService
{
    private readonly MXERPReadOnlyDbContext _context;

    /// <summary>
    /// 构造器
    /// </summary>
    public ExpressOrderItemQueryService(MXERPReadOnlyDbContext context)
    {
        _context = context;
    }

    /// <inheritdoc />
    public async Task<PagedResultDto<ExpressOrderItemDto>> GetPageAsync(GetPageExpressOrderItemsQuery query, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(query);

        // 过滤条件与 Java 侧 Mapper 一一对应 —— number/customerCode 走快递单, 其余走快递单项
        IQueryable<ExpressOrderItemSummary> queryable = _context.ExpressOrderItemSummary
            .Where(x => x.ExpressOrderItem != null)
            .WhereIf(!query.Number.IsNullOrWhiteSpace(), x => x.ExpressOrder.Number.Contains(query.Number!))
            .WhereIf(!query.CustomerCode.IsNullOrWhiteSpace(), x => x.ExpressOrder.CustomerCode.Contains(query.CustomerCode!))
            .WhereIf(!query.Grid.IsNullOrWhiteSpace(), x => x.ExpressOrderItem!.Grid.Contains(query.Grid!))
            .WhereIf(!query.OrderNumber.IsNullOrWhiteSpace(), x => x.ExpressOrderItem!.OrderNumber.Contains(query.OrderNumber!))
            .WhereIf(!query.CustomerPONumber.IsNullOrWhiteSpace(), x => x.ExpressOrderItem!.CustomerPONumber.Contains(query.CustomerPONumber!))
            .WhereIf(!query.LensName.IsNullOrWhiteSpace(), x => x.ExpressOrderItem!.LensName.Contains(query.LensName!));

        // 总数要在分页之前取
        int totalCount = await queryable.CountAsync(cancellationToken);

        // 排序与 Java 侧一致: ORDER BY eo.CreationTime DESC
        List<ExpressOrderItemDto> list = await queryable
            .OrderByDescending(x => x.ExpressOrder.CreationTime)
            .PageBy(query)
            .ProjectToType<ExpressOrderItemDto>()
            .ToListAsync(cancellationToken);

        return new PagedResultDto<ExpressOrderItemDto>(totalCount, list);
    }
}
