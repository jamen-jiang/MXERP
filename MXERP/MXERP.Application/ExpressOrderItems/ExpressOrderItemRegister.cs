using Mapster;
using MXERP.Application.ExpressOrderItems.Queries;
using MXERP.Application.Views;

namespace MXERP.Application.ExpressOrderItems;

/// <summary>
/// 快递单项查询映射: 把 <see cref="ExpressOrderItemSummary"/> 摊平成 <see cref="ExpressOrderItemDto"/>
/// <para>DTO 的审计字段取的是<b>快递单</b>的审计字段(与 Java 侧 ExpressOrderItemViewQueryMapper.xml 一致),
/// 快递单项缺失时用 0 / 空串 / default 兜底。</para>
/// </summary>
public sealed class ExpressOrderItemRegister : IRegister
{
    /// <inheritdoc />
    public void Register(TypeAdapterConfig config)
    {
        config
            .ForType<ExpressOrderItemSummary, ExpressOrderItemDto>()
            .Map(dest => dest.Id, src => src.ExpressOrderItem == null ? 0 : src.ExpressOrderItem.Id)
            .Map(dest => dest.ExpressOrderId, src => src.ExpressOrderItem.ExpressOrderId)
            .Map(dest => dest.Number, src => src.ExpressOrder.Number)
            .Map(dest => dest.CustomerCode, src => src.ExpressOrder.CustomerCode)
            .Map(
                dest => dest.Grid,
                src => src.ExpressOrderItem == null ? string.Empty : src.ExpressOrderItem.Grid
            )
            .Map(
                dest => dest.OrderNumber,
                src =>
                    src.ExpressOrderItem == null ? string.Empty : src.ExpressOrderItem.OrderNumber
            )
            .Map(
                dest => dest.CustomerPONumber,
                src =>
                    src.ExpressOrderItem == null
                        ? string.Empty
                        : src.ExpressOrderItem.CustomerPONumber
            )
            .Map(
                dest => dest.LensName,
                src => src.ExpressOrderItem == null ? string.Empty : src.ExpressOrderItem.LensName
            )
            .Map(
                dest => dest.Qty,
                src => src.ExpressOrderItem == null ? 0 : src.ExpressOrderItem.Qty
            )
            .Map(dest => dest.CreatorId, src => src.ExpressOrder.CreatorId)
            .Map(dest => dest.Creator, src => src.ExpressOrder.Creator)
            .Map(dest => dest.CreationTime, src => src.ExpressOrder.CreationTime)
            .Map(dest => dest.LastModifierId, src => src.ExpressOrder.LastModifierId)
            .Map(dest => dest.LastModifier, src => src.ExpressOrder.LastModifier)
            .Map(dest => dest.LastModificationTime, src => src.ExpressOrder.LastModificationTime);
    }
}
