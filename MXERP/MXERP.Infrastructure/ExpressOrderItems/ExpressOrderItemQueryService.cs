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
/// <para>投影没有用 Mapster 的 ProjectToType: 关联查询要把 ExpressOrder 的 Number/CustomerCode 与审计字段摊平到 DTO 上,
/// 中间形状一旦是匿名类型, ProjectToType 生成的二次投影 EF 就翻译不了, 所以直接 Select 到 <see cref="ExpressOrderItemDto"/>。</para>
/// <para>过滤与分页用 Snow 的 <c>WhereIf</c> / <c>PageBy</c> 扩展(命名空间 <c>System.Linq</c>)。</para>
/// </summary>
[ScopedService]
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
        ArgumentNullException.ThrowIfNull(query);

        IQueryable<ExpressOrderItem> items = await _itemRepository.GetQueryableAsync();
        IQueryable<ExpressOrder> orders = await _orderRepository.GetQueryableAsync();

        // 先摊平成 { item, order } 的中间形状, 再过滤, 最后投影到 DTO:
        // 过滤条件与 Java 侧 Mapper 一一对应 —— number/customerCode 走快递单, 其余走快递单项
        IQueryable<ExpressOrderItemDto> queryable = (
                from item in items
                join order in orders on item.ExpressOrderId equals (long?)order.Id into orderJoin
                from order in orderJoin.DefaultIfEmpty()
                select new { item, order })
            .WhereIf(!query.Number.IsNullOrWhiteSpace(), x => x.order != null && x.order.Number.Contains(query.Number!))
            .WhereIf(!query.CustomerCode.IsNullOrWhiteSpace(), x => x.order != null && x.order.CustomerCode.Contains(query.CustomerCode!))
            .WhereIf(!query.Grid.IsNullOrWhiteSpace(), x => x.item.Grid.Contains(query.Grid!))
            .WhereIf(!query.OrderNumber.IsNullOrWhiteSpace(), x => x.item.OrderNumber.Contains(query.OrderNumber!))
            .WhereIf(!query.CustomerPONumber.IsNullOrWhiteSpace(), x => x.item.CustomerPONumber.Contains(query.CustomerPONumber!))
            .WhereIf(!query.LensName.IsNullOrWhiteSpace(), x => x.item.LensName.Contains(query.LensName!))
            .Select(x => new ExpressOrderItemDto
            {
                Id = x.item.Id,
                ExpressOrderId = x.item.ExpressOrderId,
                Number = x.order == null ? string.Empty : x.order.Number,
                CustomerCode = x.order == null ? string.Empty : x.order.CustomerCode,
                Grid = x.item.Grid,
                OrderNumber = x.item.OrderNumber,
                CustomerPONumber = x.item.CustomerPONumber,
                LensName = x.item.LensName,
                Qty = x.item.Qty,
                CreatorId = x.order == null ? 0 : x.order.CreatorId,
                Creator = x.order == null ? string.Empty : x.order.Creator,
                CreationTime = x.order == null ? default : x.order.CreationTime,
                LastModifierId = x.order == null ? null : x.order.LastModifierId,
                LastModifier = x.order == null ? null : x.order.LastModifier,
                LastModificationTime = x.order == null ? null : x.order.LastModificationTime,
            });

        // 总数要在分页之前取
        int totalCount = await queryable.CountAsync(cancellationToken);

        // 排序与 Java 侧一致: ORDER BY eo.CreatedOn DESC
        List<ExpressOrderItemDto> list = await queryable
            .OrderByDescending(x => x.CreationTime)
            .PageBy(query)
            .ToListAsync(cancellationToken);

        return new PagedResultDto<ExpressOrderItemDto>(totalCount, list);
    }
}
