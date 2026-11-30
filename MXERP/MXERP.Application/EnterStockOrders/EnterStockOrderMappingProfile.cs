using Mapster;
using MXERP.Application.EnterStockOrders.Queries;
using MXERP.Domain.EnterStockOrders;

namespace MXERP.Application.EnterStockOrders;

/// <summary>
/// 入库单映射配置
/// </summary>
/// <remarks>
/// 入库单主体不摊平任何维表, 成员名与实体一一对应;
/// 入库单项要摊平产品/供应商/仓库, 用 <see cref="EnterStockOrderItemJoinShape"/> 承载连接结果。
/// <para>产品列表(SkuItems)与关联号(RelationNumber)是由入库单项汇总出来的拼接串, 由查询服务回填, 不走投影。</para>
/// </remarks>
public sealed class EnterStockOrderMappingProfile : IRegister
{
    /// <inheritdoc />
    public void Register(TypeAdapterConfig config)
    {
        config.ForType<EnterStockOrder, EnterStockOrderDto>();

        config.ForType<EnterStockOrderItemJoinShape, EnterStockOrderItemDto>()
            .Map(dest => dest.Id, src => src.Item.Id)
            .Map(dest => dest.EnterStockOrderId, src => src.Item.EnterStockOrderId ?? 0)
            .Map(dest => dest.SpuId, src => src.Item.SpuId)
            .Map(dest => dest.SkuId, src => src.Item.SkuId)
            .Map(dest => dest.WarehouseId, src => src.Item.WarehouseId)
            .Map(dest => dest.Qty, src => src.Item.Qty)
            .Map(dest => dest.ReversalQty, src => src.Item.ReversalQty)
            .Map(dest => dest.Price, src => src.Item.Price)
            .Map(dest => dest.SkuAttributes, src => src.Item.SkuAttributes)
            .Map(dest => dest.OtherAttributes, src => src.Item.OtherAttributes)
            .Map(dest => dest.SpuCode, src => src.Spu == null ? null : src.Spu.Code)
            .Map(dest => dest.SpuName, src => src.Spu == null ? null : src.Spu.Name)
            .Map(dest => dest.SpuDescription, src => src.Spu == null ? null : src.Spu.Description)
            .Map(dest => dest.SupplierId, src => src.Spu == null ? (long?)null : src.Spu.SupplierId)
            .Map(dest => dest.SupplierCode, src => src.Supplier == null ? null : src.Supplier.Code)
            .Map(dest => dest.SupplierName, src => src.Supplier == null ? null : src.Supplier.Name)
            .Map(dest => dest.WarehouseCode, src => src.Warehouse == null ? null : src.Warehouse.Code)
            .Map(dest => dest.WarehouseName, src => src.Warehouse == null ? null : src.Warehouse.Name);
    }
}
