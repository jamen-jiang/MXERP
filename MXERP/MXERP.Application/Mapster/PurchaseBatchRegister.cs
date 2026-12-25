using Mapster;
using MXERP.Application.PurchaseBatches;
using MXERP.Application.PurchaseBatches.Queries;
using MXERP.Application.PurchaseBatchItems.Queries;
using MXERP.Application.Summarys;

namespace MXERP.Application.Mapster;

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
            .Map(dest => dest, src => src)
            .Map(dest => dest, src => src.PurchaseBatch)
            .Map(dest => dest.DepartmentCode, src => src.Department.Code)
            .Map(dest => dest.DepartmentName, src => src.Department.Name)
            .Map(dest => dest.StoreCode, src => src.Store.Code)
            .Map(dest => dest.StoreName, src => src.Store.Name)
            .Map(dest => dest.CompanyCode, src => src.Company.Code)
            .Map(dest => dest.CompanyName, src => src.Company.Name)
            .Map(dest => dest.CustomerGroupCode, src => src.CustomerGroup.Code)
            .Map(dest => dest.CustomerGroupName, src => src.CustomerGroup.Name)
            .Map(dest => dest.AuditLogs, src => src.AuditLogs.OrderByDescending(x => x.Id))
            .Map(dto => dto.RelationId, domain => domain.RelationId)
            .Map(dto => dto.RelationItemId, domain => domain.RelationItemId)
            .Map(dto => dto.PurchaseBatchSpus, domain => domain.PurchaseBatchSpuSummarys);

        config
            .ForType<PurchaseBatchSpuSummary, PurchaseBatchSpuDto>()
            .Map(dto => dto, domain => domain)
            .Map(dto => dto.SalesSpuCode, domain => domain.SalesSpu.Code)
            .Map(dto => dto.SalesSpuName, domain => domain.SalesSpu.Name)
            .Map(dto => dto.SalesSpuDescription, domain => domain.SalesSpu.Description)
            .Map(dto => dto.CustomerSpuCode, domain => domain.CustomerSpu.Code)
            .Map(dto => dto.CustomerSpuBagNumber, domain => domain.CustomerSpu.BagNumber)
            .Map(dto => dto.BrandId, domain => domain.CustomerSpu.BrandId)
            .Map(dto => dto.BrandCode, domain => domain.Brand.Code)
            .Map(dto => dto.BrandName, domain => domain.Brand.Name)
            .Map(dto => dto.SpuCode, domain => domain.Spu.Code)
            .Map(dto => dto.SpuName, domain => domain.Spu.Name)
            .Map(dto => dto.SpuDescription, domain => domain.Spu.Description)
            .Map(dto => dto.SupplierId, domain => domain.Supplier.Id)
            .Map(dto => dto.SupplierCode, domain => domain.Supplier.Code)
            .Map(dto => dto.SupplierOldCode, domain => domain.Supplier.OldCode)
            .Map(dto => dto.SupplierName, domain => domain.Supplier.Name)
            .Map(dto => dto.WarehouseCode, domain => domain.Warehouse.Code)
            .Map(dto => dto.WarehouseName, domain => domain.Warehouse.Name);

        config
            .ForType<PurchaseBatchItemSummary, PurchaseBatchItemDto>()
            .Map(dto => dto, domain => domain)
            .Map(dto => dto, domain => domain.PurchaseBatchItem)
            .Map(dto => dto.SalesSpuCode, domain => domain.SalesSpu.Code)
            .Map(dto => dto.SalesSpuName, domain => domain.SalesSpu.Name)
            .Map(dto => dto.SalesSpuDescription, domain => domain.SalesSpu.Description)
            .Map(dto => dto.SalesSpuPacketInfo, domain => domain.SalesSpu.BulkOrderPacketInfo)
            .Map(dto => dto.CustomerSpuCode, domain => domain.CustomerSpu.Code)
            .Map(dto => dto.CustomerSpuBagNumber, domain => domain.CustomerSpu.BagNumber)
            .Map(dto => dto.BrandCode, domain => domain.Brand.Code)
            .Map(dto => dto.BrandName, domain => domain.Brand.Name);

        config
            .ForType<PurchaseBatchItemExpandedSummary, PurchaseBatchItemExpandedDto>()
            .Map(dto => dto.UniqueKey, domain => domain.UniqueKey)
            .Map(dto => dto, domain => domain.PurchaseBatch)
            .Map(dto => dto.Id, domain => domain.PurchaseBatchId)
            .Map(dto => dto.PurchaseBatchId, domain => domain.PurchaseBatchId)
            .Map(dto => dto.SalesSpuId, domain => domain.SalesSpuId)
            .Map(dto => dto.CustomerSpuId, domain => domain.CustomerSpuId)
            .Map(dto => dto.SpuId, domain => domain.SpuId)
            .Map(dto => dto.WarehouseId, domain => domain.WarehouseId)
            .Map(dto => dto.Qty, domain => domain.Qty)
            .Map(dto => dto.PurchaseQty, domain => domain.PurchaseQty)
            .Map(dto => dto.LeaveStockQty, domain => domain.LeaveStockQty)
            .Map(dto => dto.PendingLeaveStockQty, domain => domain.PendingLeaveStockQty)
            .Map(dto => dto.RelationId, domain => domain.RelationId)
            .Map(dto => dto.RelationItemId, domain => domain.RelationItemId)
            .Map(
                dto => dto.DepartmentCode,
                domain => domain.Department == null ? null : domain.Department.Code
            )
            .Map(
                dto => dto.DepartmentName,
                domain => domain.Department == null ? null : domain.Department.Name
            )
            .Map(
                dto => dto.CompanyCode,
                domain => domain.Company == null ? null : domain.Company.Code
            )
            .Map(
                dto => dto.CompanyName,
                domain => domain.Company == null ? null : domain.Company.Name
            )
            .Map(dto => dto.StoreCode, domain => domain.Store == null ? null : domain.Store.Code)
            .Map(dto => dto.StoreName, domain => domain.Store == null ? null : domain.Store.Name)
            .Map(
                dto => dto.CustomerGroupCode,
                domain => domain.CustomerGroup == null ? null : domain.CustomerGroup.Code
            )
            .Map(
                dto => dto.CustomerGroupName,
                domain => domain.CustomerGroup == null ? null : domain.CustomerGroup.Name
            )
            .Map(
                dto => dto.SalesSpuCode,
                domain => domain.SalesSpu == null ? null : domain.SalesSpu.Code
            )
            .Map(
                dto => dto.SalesSpuName,
                domain => domain.SalesSpu == null ? null : domain.SalesSpu.Name
            )
            .Map(
                dto => dto.SalesSpuDescription,
                domain => domain.SalesSpu == null ? null : domain.SalesSpu.Description
            )
            .Map(
                dto => dto.CustomerSpuCode,
                domain => domain.CustomerSpu == null ? null : domain.CustomerSpu.Code
            )
            .Map(
                dto => dto.CustomerSpuBagNumber,
                domain => domain.CustomerSpu == null ? null : domain.CustomerSpu.BagNumber
            )
            .Map(
                dto => dto.BrandId,
                domain => domain.CustomerSpu == null ? (long?)null : domain.CustomerSpu.BrandId
            )
            .Map(dto => dto.BrandCode, domain => domain.Brand == null ? null : domain.Brand.Code)
            .Map(dto => dto.BrandName, domain => domain.Brand == null ? null : domain.Brand.Name)
            .Map(dto => dto.SpuCode, domain => domain.Spu == null ? null : domain.Spu.Code)
            .Map(dto => dto.SpuName, domain => domain.Spu == null ? null : domain.Spu.Name)
            .Map(
                dto => dto.SpuDescription,
                domain => domain.Spu == null ? null : domain.Spu.Description
            )
            .Map(
                dto => dto.SupplierId,
                domain => domain.Supplier == null ? (long?)null : domain.Supplier.Id
            )
            .Map(
                dto => dto.SupplierCode,
                domain => domain.Supplier == null ? null : domain.Supplier.Code
            )
            .Map(
                dto => dto.SupplierName,
                domain => domain.Supplier == null ? null : domain.Supplier.Name
            )
            .Map(
                dto => dto.WarehouseCode,
                domain => domain.Warehouse == null ? null : domain.Warehouse.Code
            )
            .Map(
                dto => dto.WarehouseName,
                domain => domain.Warehouse == null ? null : domain.Warehouse.Name
            )
            .Map(dto => dto.CreatorId, domain => domain.PurchaseBatch.CreatorId)
            .Map(dto => dto.Creator, domain => domain.PurchaseBatch.Creator)
            .Map(dto => dto.CreationTime, domain => domain.PurchaseBatch.CreationTime)
            .Map(dto => dto.LastModifierId, domain => domain.PurchaseBatch.LastModifierId)
            .Map(dto => dto.LastModifier, domain => domain.PurchaseBatch.LastModifier)
            .Map(
                dto => dto.LastModificationTime,
                domain => domain.PurchaseBatch.LastModificationTime
            )
            .Map(dto => dto.SkuInfos, domain => domain.PurchaseBatchItemSummarys);
    }
}
