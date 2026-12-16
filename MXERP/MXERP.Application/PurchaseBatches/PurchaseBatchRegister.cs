using Mapster;
using MXERP.Application.PurchaseBatches.Queries;
using MXERP.Application.Summarys;

namespace MXERP.Application.PurchaseBatches;

/// <summary>
/// 采购批次查询视图映射。
/// </summary>
public sealed class PurchaseBatchRegister : IRegister
{
    /// <inheritdoc />
    public void Register(TypeAdapterConfig config)
    {
        config
            .ForType<PurchaseBatchSummary, PurchaseBatchDto>()
            .Map(dest => dest.Id, src => src.PurchaseBatch.Id)
            .Map(dest => dest.Number, src => src.PurchaseBatch.Number)
            .Map(dest => dest.ProductType, src => src.PurchaseBatch.ProductType)
            .Map(dest => dest.PurchaseOrderNumber, src => src.PurchaseBatch.PurchaseOrderNumber)
            .Map(dest => dest.RelationType, src => src.PurchaseBatch.RelationType)
            .Map(dest => dest.RelationId, src => src.RelationId)
            .Map(dest => dest.RelationItemId, src => src.RelationItemId)
            .Map(dest => dest.RelationNumber, src => src.PurchaseBatch.RelationNumber)
            .Map(
                dest => dest.RelationCustomerOrderNumber,
                src => src.PurchaseBatch.RelationCustomerOrderNumber
            )
            .Map(
                dest => dest.RelationCustomerPONumber,
                src => src.PurchaseBatch.RelationCustomerPONumber
            )
            .Map(dest => dest.RelationOrderRef, src => src.PurchaseBatch.RelationOrderRef)
            .Map(dest => dest.DepartmentId, src => src.PurchaseBatch.DepartmentId)
            .Map(
                dest => dest.DepartmentCode,
                src => src.Department == null ? null : src.Department.Code
            )
            .Map(
                dest => dest.DepartmentName,
                src => src.Department == null ? null : src.Department.Name
            )
            .Map(dest => dest.StoreCode, src => src.Store == null ? null : src.Store.Code)
            .Map(dest => dest.StoreName, src => src.Store == null ? null : src.Store.Name)
            .Map(dest => dest.CompanyId, src => src.PurchaseBatch.CompanyId)
            .Map(dest => dest.CompanyCode, src => src.Company == null ? null : src.Company.Code)
            .Map(dest => dest.CompanyName, src => src.Company == null ? null : src.Company.Name)
            .Map(
                dest => dest.SalesSpuId,
                src =>
                    src.PurchaseBatchItemSummary == null
                    || src.PurchaseBatchItemSummary.SalesSpu == null
                        ? (long?)null
                        : src.PurchaseBatchItemSummary.SalesSpu.Id
            )
            .Map(
                dest => dest.SalesSpuCode,
                src =>
                    src.PurchaseBatchItemSummary == null
                    || src.PurchaseBatchItemSummary.SalesSpu == null
                        ? null
                        : src.PurchaseBatchItemSummary.SalesSpu.Code
            )
            .Map(
                dest => dest.SalesSpuName,
                src =>
                    src.PurchaseBatchItemSummary == null
                    || src.PurchaseBatchItemSummary.SalesSpu == null
                        ? null
                        : src.PurchaseBatchItemSummary.SalesSpu.Name
            )
            .Map(
                dest => dest.SalesSpuDescription,
                src =>
                    src.PurchaseBatchItemSummary == null
                    || src.PurchaseBatchItemSummary.SalesSpu == null
                        ? null
                        : src.PurchaseBatchItemSummary.SalesSpu.Description
            )
            .Map(dest => dest.SkuItems, src => src.SkuItems)
            .Map(dest => dest.Qty, src => src.PurchaseBatch.Qty)
            .Map(dest => dest.PurchaseQty, src => src.PurchaseBatch.PurchaseQty)
            .Map(dest => dest.LeaveStockQty, src => src.PurchaseBatch.LeaveStockQty)
            .Map(
                dest => dest.OweQty,
                src => src.PurchaseBatch.Qty - src.PurchaseBatch.LeaveStockQty
            )
            .Map(dest => dest.PendingLeaveStockQty, src => src.PendingLeaveStockQty)
            .Map(dest => dest.Status, src => src.PurchaseBatch.Status)
            .Map(dest => dest.Remark, src => src.PurchaseBatch.Remark)
            .Map(dest => dest.CreatorId, src => src.PurchaseBatch.CreatorId)
            .Map(dest => dest.Creator, src => src.PurchaseBatch.Creator)
            .Map(dest => dest.CreationTime, src => src.PurchaseBatch.CreationTime)
            .Map(dest => dest.LastModifierId, src => src.PurchaseBatch.LastModifierId)
            .Map(dest => dest.LastModifier, src => src.PurchaseBatch.LastModifier)
            .Map(dest => dest.LastModificationTime, src => src.PurchaseBatch.LastModificationTime)
            .Map(
                dest => dest.SkuInfos,
                src => src.PurchaseBatchItemSummarys.OrderBy(x => x.PurchaseBatchItem.Id)
            )
            .Map(dest => dest.AuditLogs, src => src.AuditLogs.OrderByDescending(x => x.Id));

        config
            .ForType<PurchaseBatchItemSummary, PurchaseBatchItemDto>()
            .Map(dest => dest.Id, src => src.PurchaseBatchItem.Id)
            .Map(dest => dest.PurchaseBatchId, src => src.PurchaseBatchItem.PurchaseBatchId)
            .Map(dest => dest.RelationItemId, src => src.PurchaseBatchItem.RelationItemId)
            .Map(
                dest => dest.SalesSpuId,
                src => src.SalesSpu == null ? (long?)null : src.SalesSpu.Id
            )
            .Map(dest => dest.SalesSpuCode, src => src.SalesSpu == null ? null : src.SalesSpu.Code)
            .Map(dest => dest.SalesSpuName, src => src.SalesSpu == null ? null : src.SalesSpu.Name)
            .Map(
                dest => dest.SalesSpuDescription,
                src => src.SalesSpu == null ? null : src.SalesSpu.Description
            )
            .Map(
                dest => dest.SalesSpuPacketInfo,
                src => src.SalesSpu == null ? null : src.SalesSpu.BulkOrderPacketInfo
            )
            .Map(
                dest => dest.CustomerSpuId,
                src => src.CustomerSpu == null ? (long?)null : src.CustomerSpu.Id
            )
            .Map(
                dest => dest.CustomerSpuCode,
                src => src.CustomerSpu == null ? null : src.CustomerSpu.Code
            )
            .Map(
                dest => dest.CustomerSpuBagNumber,
                src => src.CustomerSpu == null ? null : src.CustomerSpu.BagNumber
            )
            .Map(dest => dest.BrandId, src => src.Brand == null ? (long?)null : src.Brand.Id)
            .Map(dest => dest.BrandCode, src => src.Brand == null ? null : src.Brand.Code)
            .Map(dest => dest.BrandName, src => src.Brand == null ? null : src.Brand.Name)
            .Map(dest => dest.SkuId, src => src.PurchaseBatchItem.SkuId)
            .Map(dest => dest.SpuId, src => src.PurchaseBatchItem.SpuId)
            .Map(
                dest => dest.SpuCode,
                src =>
                    src.SkuSummary == null || src.SkuSummary.Spu == null
                        ? null
                        : src.SkuSummary.Spu.Code
            )
            .Map(
                dest => dest.SpuName,
                src =>
                    src.SkuSummary == null || src.SkuSummary.Spu == null
                        ? null
                        : src.SkuSummary.Spu.Name
            )
            .Map(
                dest => dest.SpuDescription,
                src =>
                    src.SkuSummary == null || src.SkuSummary.Spu == null
                        ? null
                        : src.SkuSummary.Spu.Description
            )
            .Map(
                dest => dest.SupplierId,
                src =>
                    src.SkuSummary == null || src.SkuSummary.Supplier == null
                        ? (long?)null
                        : src.SkuSummary.Supplier.Id
            )
            .Map(
                dest => dest.SupplierCode,
                src =>
                    src.SkuSummary == null || src.SkuSummary.Supplier == null
                        ? null
                        : src.SkuSummary.Supplier.Code
            )
            .Map(
                dest => dest.SupplierOldCode,
                src =>
                    src.SkuSummary == null || src.SkuSummary.Supplier == null
                        ? null
                        : src.SkuSummary.Supplier.OldCode
            )
            .Map(
                dest => dest.SupplierName,
                src =>
                    src.SkuSummary == null || src.SkuSummary.Supplier == null
                        ? null
                        : src.SkuSummary.Supplier.Name
            )
            .Map(
                dest => dest.WarehouseId,
                src => src.Warehouse == null ? (long?)null : src.Warehouse.Id
            )
            .Map(
                dest => dest.WarehouseCode,
                src => src.Warehouse == null ? null : src.Warehouse.Code
            )
            .Map(
                dest => dest.WarehouseName,
                src => src.Warehouse == null ? null : src.Warehouse.Name
            )
            .Map(dest => dest.Qty, src => src.PurchaseBatchItem.Qty)
            .Map(dest => dest.PurchaseQty, src => src.PurchaseBatchItem.PurchaseQty)
            .Map(dest => dest.LeaveStockQty, src => src.PurchaseBatchItem.LeaveStockQty)
            .Map(
                dest => dest.OweQty,
                src => src.PurchaseBatchItem.Qty - src.PurchaseBatchItem.LeaveStockQty
            )
            .Map(dest => dest.PendingLeaveStockQty, src => src.PendingLeaveStockQty)
            .Map(
                dest => dest.CanLeaveStockQty,
                src =>
                    src.PurchaseBatchItem.Qty
                    - src.PurchaseBatchItem.LeaveStockQty
                    - src.PendingLeaveStockQty
            )
            .Map(
                dest => dest.Price,
                src =>
                    src.SkuSummary == null || src.SkuSummary.Spu == null
                        ? 0m
                        : src.SkuSummary.Spu.PurchasePrice
            )
            .Map(
                dest => dest.SpuAttributes,
                src =>
                    src.SkuSummary == null || src.SkuSummary.Spu == null
                        ? null
                        : src.SkuSummary.Spu.Attributes
            )
            .Map(dest => dest.SpecAttributes, src => src.PurchaseBatchItem.SpecAttributes)
            .Map(dest => dest.OtherAttributes, src => src.PurchaseBatchItem.OtherAttributes);
    }
}
