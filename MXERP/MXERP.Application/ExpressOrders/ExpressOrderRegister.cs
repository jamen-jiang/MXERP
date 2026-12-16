using Mapster;
using MXERP.Application.ExpressOrders.Queries;
using MXERP.Application.Summarys;
using MXERP.Domain.ExpressOrders;

namespace MXERP.Application.ExpressOrders;

/// <summary>
/// 快递单查询映射: 详情与按单号查询带出快递单项。
/// <para>子项按 Id 排序; ProjectToType 不会自动补 ORDER BY。</para>
/// <para>快递单项分页走 <see cref="ExpressOrderItemSummary"/> 摊平: DTO 的审计字段取的是<b>快递单</b>的审计字段
/// (与 Java 侧 ExpressOrderItemViewQueryMapper.xml 一致), 快递单项缺失时用 0 / 空串 / default 兜底。</para>
/// </summary>
public sealed class ExpressOrderRegister : IRegister
{
    /// <inheritdoc />
    public void Register(TypeAdapterConfig config)
    {
        config.ForType<ExpressOrder, ExpressOrderDto>()
            .Map(dest => dest.ExpressOrderItems, src => src.ExpressOrderItems.OrderBy(x => x.Id));

        config.ForType<ExpressOrderItemSummary, ExpressOrderItemQueryDto>()
            .Map(dest => dest.Id, src => src.ExpressOrderItem == null ? 0 : src.ExpressOrderItem.Id)
            .Map(dest => dest.ExpressOrderId, src => src.ExpressOrderItem.ExpressOrderId)
            .Map(dest => dest.Number, src => src.ExpressOrder.Number)
            .Map(dest => dest.CustomerCode, src => src.ExpressOrder.CustomerCode)
            .Map(dest => dest.Grid, src => src.ExpressOrderItem == null ? string.Empty : src.ExpressOrderItem.Grid)
            .Map(dest => dest.OrderNumber, src => src.ExpressOrderItem == null ? string.Empty : src.ExpressOrderItem.OrderNumber)
            .Map(dest => dest.CustomerPONumber, src => src.ExpressOrderItem == null ? string.Empty : src.ExpressOrderItem.CustomerPONumber)
            .Map(dest => dest.LensName, src => src.ExpressOrderItem == null ? string.Empty : src.ExpressOrderItem.LensName)
            .Map(dest => dest.Qty, src => src.ExpressOrderItem == null ? 0 : src.ExpressOrderItem.Qty)
            .Map(dest => dest.CreatorId, src => src.ExpressOrder.CreatorId)
            .Map(dest => dest.Creator, src => src.ExpressOrder.Creator)
            .Map(dest => dest.CreationTime, src => src.ExpressOrder.CreationTime)
            .Map(dest => dest.LastModifierId, src => src.ExpressOrder.LastModifierId)
            .Map(dest => dest.LastModifier, src => src.ExpressOrder.LastModifier)
            .Map(dest => dest.LastModificationTime, src => src.ExpressOrder.LastModificationTime);
    }
}
