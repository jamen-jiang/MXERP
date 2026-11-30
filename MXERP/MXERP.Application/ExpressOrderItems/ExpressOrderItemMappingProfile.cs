using Mapster;
using MXERP.Application.ExpressOrderItems.Queries;
using Snow.ObjectMapping;

namespace MXERP.Application.ExpressOrderItems;

/// <summary>
/// 快递单项查询映射: 把「快递单项左连接快递单」的中间形状摊平成 <see cref="ExpressOrderItemDto"/>
/// <para>DTO 的审计字段取的是<b>快递单</b>的审计字段(与 Java 侧 ExpressOrderItemViewQueryMapper.xml 一致),
/// 快递单缺失时用 0 / 空串 / default 兜底。</para>
/// </summary>
public sealed class ExpressOrderItemMappingProfile : IRegister
{
    /// <inheritdoc />
    public void Register(TypeAdapterConfig config)
    {
        config.ForType<ExpressOrderItemJoinShape, ExpressOrderItemDto>()
            .Map(dest => dest.Id, src => src.Item.Id)
            .Map(dest => dest.ExpressOrderId, src => src.Item.ExpressOrderId)
            .Map(dest => dest.Number, src => src.Order == null ? string.Empty : src.Order.Number)
            .Map(dest => dest.CustomerCode, src => src.Order == null ? string.Empty : src.Order.CustomerCode)
            .Map(dest => dest.Grid, src => src.Item.Grid)
            .Map(dest => dest.OrderNumber, src => src.Item.OrderNumber)
            .Map(dest => dest.CustomerPONumber, src => src.Item.CustomerPONumber)
            .Map(dest => dest.LensName, src => src.Item.LensName)
            .Map(dest => dest.Qty, src => src.Item.Qty)
            .Map(dest => dest.CreatorId, src => src.Order == null ? 0 : src.Order.CreatorId)
            .Map(dest => dest.Creator, src => src.Order == null ? string.Empty : src.Order.Creator)
            .Map(dest => dest.CreationTime, src => src.Order == null ? default : src.Order.CreationTime)
            .Map(dest => dest.LastModifierId, src => src.Order == null ? null : src.Order.LastModifierId)
            .Map(dest => dest.LastModifier, src => src.Order == null ? null : src.Order.LastModifier)
            .Map(dest => dest.LastModificationTime, src => src.Order == null ? null : src.Order.LastModificationTime);
    }
}
