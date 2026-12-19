using Snow.DependencyInjection;
using Snow.Exceptions;

namespace MXERP.Domain.OrderEvents;

/// <summary>
/// 订单事件领域服务
/// </summary>
[ScopedService]
public class OrderEventDomainService
{
    private readonly IOrderEventRepository _orderEventRepository;

    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="orderEventRepository">订单事件仓储</param>
    public OrderEventDomainService(IOrderEventRepository orderEventRepository)
    {
        _orderEventRepository = orderEventRepository;
    }

    /// <summary>
    /// 修改订单事件
    /// </summary>
    /// <param name="id">订单事件Id</param>
    /// <param name="orderType">订单类型</param>
    /// <param name="orderStatus">订单状态</param>
    /// <param name="to">指定收件人</param>
    /// <param name="cc">指定抄送人</param>
    /// <param name="subject">标题</param>
    /// <param name="template">模版</param>
    /// <param name="remark">备注</param>
    /// <param name="departmentIds">组织机构Id列表</param>
    /// <param name="orderEventItems">订单事件项数据列表</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>订单事件聚合</returns>
    public async Task<OrderEvent> ModifyAsync(
        long id,
        string orderType,
        string orderStatus,
        string? to,
        string? cc,
        string subject,
        string template,
        string? remark,
        IReadOnlyCollection<long>? departmentIds,
        IReadOnlyCollection<OrderEventItemData>? orderEventItems,
        CancellationToken cancellationToken = default)
    {
        if (await _orderEventRepository.IsExistByOrderTypeAndOrderStatusExcludeIdAsync(orderType, orderStatus, id, cancellationToken))
        {
            throw new UserFriendlyException("订单事件已存在!");
        }
        OrderEvent? model = await _orderEventRepository.GetWithDetailsAsync(id, cancellationToken);
        if (model == null)
        {
            throw new UserFriendlyException("订单事件不存在!");
        }
        model.Modify(orderType, orderStatus, to, cc, subject, template, remark, departmentIds);
        SyncOrderEventItems(model, orderEventItems);
        return model;
    }

    /// <summary>
    /// 同步订单事件项列表
    /// </summary>
    /// <param name="orderEvent">订单事件</param>
    /// <param name="orderEventItems">订单事件项数据列表</param>
    public void SyncOrderEventItems(OrderEvent orderEvent, IReadOnlyCollection<OrderEventItemData>? orderEventItems)
    {
        IReadOnlyCollection<OrderEventItemData> target = orderEventItems ?? Array.Empty<OrderEventItemData>();

        HashSet<long> ids = target.Where(x => x.Id != null).Select(x => x.Id!.Value).ToHashSet();

        IEnumerable<OrderEventItem> toRemoves = orderEvent.OrderEventItems.Where(a => !ids.Contains(a.Id));
        foreach (OrderEventItem item in toRemoves)
        {
            orderEvent.DeleteItem(item.Id);
        }

        foreach (OrderEventItemData item in target)
        {
            if (item.Id != null && item.Id > 0)
            {
                orderEvent.ModifyItem(item.Id.Value, item.To, item.Cc, item.Remark, item.CustomerGroupIds);
            }
            else
            {
                orderEvent.AddItem(item.To, item.Cc, item.Remark, item.CustomerGroupIds);
            }
        }
    }
}
