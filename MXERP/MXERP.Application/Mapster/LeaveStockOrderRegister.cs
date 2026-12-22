using Mapster;
using MXERP.Application.LeaveStockOrders;
using MXERP.Application.LeaveStockOrders.Queries;
using MXERP.Application.Summarys;
using MXERP.Domain.LeaveStockOrders;

namespace MXERP.Application.Mapster;

/// <summary>
/// 出库单映射配置
/// </summary>
/// <remarks>
/// 出库单主体、产品项、审计日志和产品列表由 <see cref="LeaveStockOrderSummary"/> 摊平;
/// 关联号(RelationNumber)由查询服务在内存中回填。
/// </remarks>
public sealed class LeaveStockOrderRegister : IRegister
{
    /// <inheritdoc />
    public void Register(TypeAdapterConfig config)
    {
        config.ForType<LeaveStockOrder, LeaveStockOrderDto>();

        config
            .ForType<LeaveStockOrderSummary, LeaveStockOrderDto>()
            .Map(dest => dest.Id, src => src.LeaveStockOrder.Id)
            .Map(dest => dest.ProductType, src => src.LeaveStockOrder.ProductType)
            .Map(dest => dest.Number, src => src.LeaveStockOrder.Number)
            .Map(dest => dest.RelationType, src => src.LeaveStockOrder.RelationType)
            .Map(dest => dest.BusinessType, src => src.LeaveStockOrder.BusinessType)
            .Map(dest => dest.SkuItems, src => src.SkuItems)
            .Map(dest => dest.Qty, src => src.LeaveStockOrder.Qty)
            .Map(dest => dest.ReversalQty, src => src.LeaveStockOrder.ReversalQty)
            .Map(dest => dest.Status, src => src.LeaveStockOrder.Status)
            .Map(dest => dest.FinisherId, src => src.LeaveStockOrder.FinisherId)
            .Map(dest => dest.Finisher, src => src.LeaveStockOrder.Finisher)
            .Map(dest => dest.FinishedTime, src => src.LeaveStockOrder.FinishedTime)
            .Map(dest => dest.CancelerId, src => src.LeaveStockOrder.CancelerId)
            .Map(dest => dest.Canceler, src => src.LeaveStockOrder.Canceler)
            .Map(dest => dest.CanceledTime, src => src.LeaveStockOrder.CanceledTime)
            .Map(dest => dest.Remark, src => src.LeaveStockOrder.Remark)
            .Map(dest => dest.SkuInfos, src => src.LeaveStockOrderItemSummarys)
            .Map(
                dest => dest.AuditLogs,
                src => src.AuditLogs.OrderByDescending(x => x.CreationTime)
            )
            .Map(dest => dest.CreatorId, src => src.LeaveStockOrder.CreatorId)
            .Map(dest => dest.Creator, src => src.LeaveStockOrder.Creator)
            .Map(dest => dest.CreationTime, src => src.LeaveStockOrder.CreationTime)
            .Map(dest => dest.LastModifierId, src => src.LeaveStockOrder.LastModifierId)
            .Map(dest => dest.LastModifier, src => src.LeaveStockOrder.LastModifier)
            .Map(
                dest => dest.LastModificationTime,
                src => src.LeaveStockOrder.LastModificationTime
            );

        config
            .ForType<LeaveStockOrderItemSummary, LeaveStockOrderItemDto>()
            .Map(dest => dest, src => src.LeaveStockOrderItem);
    }
}
