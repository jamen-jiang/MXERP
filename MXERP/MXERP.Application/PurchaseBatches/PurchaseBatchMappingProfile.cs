using Mapster;
using MXERP.Application.PurchaseBatches.Queries;

namespace MXERP.Application.PurchaseBatches;

/// <summary>
/// 采购批次映射配置: 对齐 Java 侧 PurchaseBatchItemQueryMapper 的列到字段映射
/// </summary>
/// <remarks>
/// <para>采购批次主体成员名与实体一一对应, 直接走约定映射;</para>
/// <para>采购批次项要用 <see cref="PurchaseBatchItemJoinShape"/> 把销售产品/客人镜种/品牌/产品/供应商/仓库摊平,
/// 摊平规则与 Java mapper 的 LEFT JOIN + 列别名一致: 维表命中取维表列, 未命中回退到明细上的冗余列。</para>
/// <para>待出货数量(PendingLeaveStockQty) 在 Java 里是相关子查询, 这里由查询服务按批次回填, 不在投影里算。</para>
/// </remarks>
public sealed class PurchaseBatchMappingProfile : IRegister
{
    /// <inheritdoc />
    public void Register(TypeAdapterConfig config)
    {
        config.ForType<PurchaseBatchItemJoinShape, PurchaseBatchItemDto>()
            .Map(dest => dest.Id, src => src.Item.Id)
            .Map(dest => dest.PurchaseBatchId, src => src.Item.PurchaseBatchId ?? 0)
            .Map(dest => dest.RelationItemId, src => src.Item.RelationItemId)
            .Map(dest => dest.SalesSpuId, src => src.Item.SalesSpuId)
            .Map(dest => dest.SalesSpuCode, src => src.SalesSpu == null ? src.Item.SalesSpuCode : src.SalesSpu.Code)
            .Map(dest => dest.SalesSpuName, src => src.SalesSpu == null ? null : src.SalesSpu.Name)
            .Map(dest => dest.SalesSpuDescription, src => src.SalesSpu == null ? null : src.SalesSpu.Description)
            .Map(dest => dest.CustomerSpuId, src => src.Item.CustomerSpuId)
            .Map(dest => dest.CustomerSpuCode, src => src.CustomerSpu == null ? src.Item.CustomerSpuCode : src.CustomerSpu.Code)
            .Map(dest => dest.CustomerSpuBagNumber, src => src.CustomerSpu == null ? null : src.CustomerSpu.BagNumber)
            .Map(dest => dest.BrandId, src => src.CustomerSpu == null ? (long?)null : src.CustomerSpu.BrandId)
            .Map(dest => dest.BrandCode, src => src.Brand == null ? null : src.Brand.Code)
            .Map(dest => dest.BrandName, src => src.Brand == null ? null : src.Brand.Name)
            .Map(dest => dest.SkuId, src => src.Item.SkuId)
            .Map(dest => dest.SpuId, src => src.Item.SpuId)
            .Map(dest => dest.SpuCode, src => src.Spu == null ? null : src.Spu.Code)
            .Map(dest => dest.SpuName, src => src.Spu == null ? null : src.Spu.Name)
            .Map(dest => dest.SpuDescription, src => src.Spu == null ? null : src.Spu.Description)
            .Map(dest => dest.SupplierId, src => src.Spu == null ? (long?)null : src.Spu.SupplierId)
            .Map(dest => dest.SupplierCode, src => src.Supplier == null ? null : src.Supplier.Code)
            .Map(dest => dest.SupplierName, src => src.Supplier == null ? null : src.Supplier.Name)
            .Map(dest => dest.WarehouseId, src => src.Item.WarehouseId)
            .Map(dest => dest.WarehouseCode, src => src.Warehouse == null ? null : src.Warehouse.Code)
            .Map(dest => dest.WarehouseName, src => src.Warehouse == null ? null : src.Warehouse.Name)
            .Map(dest => dest.Qty, src => src.Item.Qty)
            .Map(dest => dest.PurchaseQty, src => src.Item.PurchaseQty)
            .Map(dest => dest.LeaveStockQty, src => src.Item.LeaveStockQty)
            .Map(dest => dest.OweQty, src => src.Item.Qty - src.Item.LeaveStockQty)
            .Map(dest => dest.Price, src => src.Spu == null ? 0m : src.Spu.PurchasePrice)
            .Map(dest => dest.SkuAttributes, src => src.Item.SkuAttributes)
            .Map(dest => dest.OtherAttributes, src => src.Item.OtherAttributes);
    }
}
