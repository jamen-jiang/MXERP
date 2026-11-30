using Mapster;
using MXERP.Application.LeaveWarehouseOrders.Queries;
using Snow.DependencyInjection;

namespace MXERP.Application.LeaveWarehouseOrders;

/// <summary>
/// 出仓单映射配置: 对齐 Java 侧 Mapper 的列到字段映射
/// </summary>
public sealed class LeaveWarehouseOrderMappingProfile : IRegister
{
    /// <inheritdoc />
    public void Register(TypeAdapterConfig config)
    {
        config.ForType<LeaveWarehouseOrderItemJoinShape, LeaveWarehouseOrderItemDto>()
            .Map(dest => dest.Id, src => src.Item.Id)
            .Map(dest => dest.LeaveWarehouseOrderId, src => src.Item.LeaveWarehouseOrderId ?? 0)
            .Map(dest => dest.LeaveStockBatchId, src => src.Item.LeaveStockBatchId)
            .Map(dest => dest.LeaveStockBatchNumber, src => src.Item.LeaveStockBatchNumber)
            .Map(dest => dest.RelationType, src => src.LeaveStockBatch == null ? null : src.LeaveStockBatch.RelationType)
            .Map(dest => dest.RelationId, src => src.LeaveStockBatch == null ? (long?)null : src.LeaveStockBatch.RelationId)
            .Map(dest => dest.RelationNumber, src => src.LeaveStockBatch == null ? null : src.LeaveStockBatch.RelationNumber)
            .Map(dest => dest.RelationCustomerOrderNumber, src => src.LeaveStockBatch == null ? null : src.LeaveStockBatch.RelationCustomerOrderNumber)
            .Map(dest => dest.RelationCustomerPONumber, src => src.LeaveStockBatch == null ? null : src.LeaveStockBatch.RelationCustomerPONumber)
            .Map(dest => dest.SalesSpuId, src => src.Item.SalesSpuId)
            .Map(dest => dest.SalesSpuCode, src => src.SalesSpu == null ? src.Item.SalesSpuCode : src.SalesSpu.Code)
            .Map(dest => dest.SalesSpuName, src => src.SalesSpu == null ? null : src.SalesSpu.Name)
            .Map(dest => dest.SpuId, src => src.Item.SpuId)
            .Map(dest => dest.SpuCode, src => src.Spu == null ? null : src.Spu.Code)
            .Map(dest => dest.SpuName, src => src.Spu == null ? null : src.Spu.Name)
            .Map(dest => dest.Qty, src => src.Item.Qty)
            .Map(dest => dest.Price, src => src.Item.Price)
            .Map(dest => dest.CurrencyCode, src => src.Currency == null ? null : src.Currency.Code)
            .Map(dest => dest.Remark, src => src.Item.Remark);
    }
}
