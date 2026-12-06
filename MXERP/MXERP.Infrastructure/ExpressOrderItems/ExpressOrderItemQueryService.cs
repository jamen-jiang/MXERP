using Mapster;
using Microsoft.EntityFrameworkCore;
using MXERP.Application.ExpressOrderItems.Queries;
using MXERP.Domain.ExpressOrders;
using Snow.Application.Dtos;
using Snow.DependencyInjection;
using Snow.Domain.Repositories;

namespace MXERP.Infrastructure.ExpressOrderItems;

/// <summary>
/// 快递单项查询服务实现: 对应 Java 侧 ExpressOrderItemQueryServiceImpl + ExpressOrderItemViewQueryMapper.xml
/// <para>Java 的 XML 是 ExpressOrderItem LEFT JOIN ExpressOrder(取快递单号/客户代码与审计字段), C# 用 join ... into + DefaultIfEmpty 表达同一语义。</para>
/// <para>Java 的 XML 里手写 AND IsDeleted = 0, C# 由全局软删过滤器负责, 这里不再重复。</para>
/// <para>投影走 <c>ProjectToType</c> + <see cref="MXERP.Application.ExpressOrderItems.ExpressOrderItemMappingProfile"/>: 关联摊平与审计字段兜底都写在 Profile 里,
/// 查询方法只负责组合具名的 <see cref="ExpressOrderItemJoinShape"/>。</para>
/// <para>过滤与分页用 Snow 的 <c>WhereIf</c> / <c>PageBy</c> 扩展(命名空间 <c>System.Linq</c>)。</para>
/// </summary>
[Dependency(ServiceLifetime.Scoped)]
public class ExpressOrderItemQueryService : IExpressOrderItemQueryService
{
    private readonly IReadOnlyRepository<ExpressOrderItem> _itemRepository;
    private readonly IReadOnlyRepository<ExpressOrder> _orderRepository;

    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="itemRepository">快递单项仓储: 查询侧只依赖只读契约, 拿不到写方法</param>
    /// <param name="orderRepository">快递单仓储: 只用于补快递单号/客户代码与审计字段</param>
    public ExpressOrderItemQueryService(
        IReadOnlyRepository<ExpressOrderItem> itemRepository,
        IReadOnlyRepository<ExpressOrder> orderRepository)
    {
        _itemRepository = itemRepository;
        _orderRepository = orderRepository;
    }

    /// <inheritdoc />
    public async Task<PagedResultDto<ExpressOrderItemDto>> GetPageAsync(GetPageExpressOrderItemsQuery query, CancellationToken cancellationToken = default)
    {
        IQueryable<ExpressOrderItem> items = await _itemRepository.GetQueryableAsync();
        IQueryable<ExpressOrder> orders = await _orderRepository.GetQueryableAsync();

        // 过滤条件与 Java 侧 Mapper 一一对应 —— number/customerCode 走快递单, 其余走快递单项
        IQueryable<ExpressOrderItemJoinShape> queryable = BuildQuery(items, orders)
            .WhereIf(!query.Number.IsNullOrWhiteSpace(), x => x.Order != null && x.Order.Number.Contains(query.Number!))
            .WhereIf(!query.CustomerCode.IsNullOrWhiteSpace(), x => x.Order != null && x.Order.CustomerCode.Contains(query.CustomerCode!))
            .WhereIf(!query.Grid.IsNullOrWhiteSpace(), x => x.Item.Grid.Contains(query.Grid!))
            .WhereIf(!query.OrderNumber.IsNullOrWhiteSpace(), x => x.Item.OrderNumber.Contains(query.OrderNumber!))
            .WhereIf(!query.CustomerPONumber.IsNullOrWhiteSpace(), x => x.Item.CustomerPONumber.Contains(query.CustomerPONumber!))
            .WhereIf(!query.LensName.IsNullOrWhiteSpace(), x => x.Item.LensName.Contains(query.LensName!));

        // 总数要在分页之前取
        int totalCount = await queryable.CountAsync(cancellationToken);

        // 排序与 Java 侧一致: ORDER BY eo.CreatedOn DESC
        List<ExpressOrderItemDto> list = await queryable
            .OrderByDescending(x => x.Order == null ? default : x.Order.CreationTime)
            .PageBy(query)
            .ProjectToType<ExpressOrderItemDto>()
            .ToListAsync(cancellationToken);

        return new PagedResultDto<ExpressOrderItemDto>(totalCount, list);
    }

    /// <summary>
    /// 中间形状: 快递单项左连接快递单
    /// </summary>
    private static IQueryable<ExpressOrderItemJoinShape> BuildQuery(IQueryable<ExpressOrderItem> items, IQueryable<ExpressOrder> orders)
    {
        return from item in items
               join order in orders on item.ExpressOrderId equals (long?)order.Id into orderJoin
               from order in orderJoin.DefaultIfEmpty()
               select new ExpressOrderItemJoinShape
               {
                   Item = item,
                   Order = order,
               };
    }
}
