using Mapster;
using MXERP.Application.LeaveStockBatches;
using MXERP.Application.LeaveStockBatches.Queries;
using MXERP.Application.LeaveStockBatchItems.Queries;
using MXERP.Application.Summarys;
using Snow.DependencyInjection;

namespace MXERP.Application.Mapster;

/// <summary>
/// 出库批次 Summary 与查询响应映射。
/// </summary>
public sealed class LeaveStockBatchRegister : IRegister
{
    /// <inheritdoc />
    public void Register(TypeAdapterConfig config)
    {
        config
            .ForType<LeaveStockBatchSummary, LeaveStockBatchDto>()
            .Map(dto => dto, domain => domain.LeaveStockBatch)
            .Map(dto => dto.DepartmentCode, domain => domain.Department.Code)
            .Map(dto => dto.DepartmentName, domain => domain.Department.Name)
            .Map(dto => dto.StoreCode, domain => domain.Store.Code)
            .Map(dto => dto.StoreName, domain => domain.Store.Name)
            .Map(dto => dto.CompanyCode, domain => domain.Company.Code)
            .Map(dto => dto.CompanyName, domain => domain.Company.Name)
            .Map(dto => dto.CustomerGroupCode, domain => domain.CustomerGroup.Code)
            .Map(dto => dto.CustomerGroupName, domain => domain.CustomerGroup.Name)
            .Map(dto => dto.LeaveStockBatchSpus, domain => domain.LeaveStockBatchSpuSummarys)
            .Map(dto => dto.SkuInfos, domain => domain.LeaveStockBatchItemSummarys)
            .Map(
                dto => dto.LeaveStockBatchWorkSteps,
                domain => domain.LeaveStockBatchWorkStepSummarys
            )
            .Map(
                dto => dto.LeaveStockBatchTrackings,
                domain => domain.LeaveStockBatchTrackingSummarys
            )
            .Map(dto => dto.AuditLogs, domain => domain.AuditLogs);

        config
            .ForType<LeaveStockBatchSpuSummary, LeaveStockBatchSpuDto>()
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
            .ForType<LeaveStockBatchItemSummary, LeaveStockBatchItemDto>()
            .Map(dto => dto, domain => domain)
            .Map(dto => dto, domain => domain.LeaveStockBatchItem)
            .Map(dto => dto.SalesSpuCode, domain => domain.SalesSpu.Code)
            .Map(dto => dto.SalesSpuName, domain => domain.SalesSpu.Name)
            .Map(dto => dto.SalesSpuDescription, domain => domain.SalesSpu.Description)
            .Map(dto => dto.CustomerSpuCode, domain => domain.CustomerSpu.Code)
            .Map(dto => dto.CustomerSpuBagNumber, domain => domain.CustomerSpu.BagNumber)
            .Map(dto => dto.BrandCode, domain => domain.Brand.Code)
            .Map(dto => dto.BrandName, domain => domain.Brand.Name);

        config
            .ForType<LeaveStockBatchItemExpandedSummary, LeaveStockBatchItemExpandedDto>()
            .Map(dto => dto.UniqueKey, domain => domain.UniqueKey)
            .Map(dto => dto.SkuInfos, domain => domain.LeaveStockBatchItemSummarys)
            .Map(dto => dto.Id, domain => domain.LeaveStockBatchId)
            .Map(dto => dto.LeaveStockBatchId, domain => domain.LeaveStockBatchId)
            .Map(dto => dto.SalesSpuId, domain => domain.SalesSpuId)
            .Map(dto => dto.CustomerSpuId, domain => domain.CustomerSpuId)
            .Map(dto => dto.SpuId, domain => domain.SpuId)
            .Map(dto => dto.WarehouseId, domain => domain.WarehouseId)
            .Map(dto => dto.Qty, domain => domain.Qty)
            .Map(dto => dto.LeaveStockQty, domain => domain.LeaveStockQty)
            .Map(dto => dto.BillingQty, domain => domain.BillingQty)
            .Map(dto => dto.ProductType, domain => domain.LeaveStockBatch.ProductType)
            .Map(dto => dto.Number, domain => domain.LeaveStockBatch.Number)
            .Map(dto => dto.LeaveStockPlanId, domain => domain.LeaveStockBatch.LeaveStockPlanId)
            .Map(dto => dto.PurchaseBatchId, domain => domain.LeaveStockBatch.PurchaseBatchId)
            .Map(
                dto => dto.PurchaseBatchNumber,
                domain => domain.LeaveStockBatch.PurchaseBatchNumber
            )
            .Map(dto => dto.RelationType, domain => domain.LeaveStockBatch.RelationType)
            .Map(dto => dto.RelationId, domain => domain.LeaveStockBatch.RelationId)
            .Map(dto => dto.RelationItemId, domain => domain.LeaveStockBatch.RelationItemId)
            .Map(dto => dto.RelationNumber, domain => domain.LeaveStockBatch.RelationNumber)
            .Map(
                dto => dto.RelationCustomerOrderNumber,
                domain => domain.LeaveStockBatch.RelationCustomerOrderNumber
            )
            .Map(
                dto => dto.RelationCustomerPONumber,
                domain => domain.LeaveStockBatch.RelationCustomerPONumber
            )
            .Map(dto => dto.RelationOrderRef, domain => domain.LeaveStockBatch.RelationOrderRef)
            .Map(dto => dto.DepartmentId, domain => domain.LeaveStockBatch.DepartmentId)
            .Map(
                dto => dto.DepartmentCode,
                domain => domain.Department == null ? null : domain.Department.Code
            )
            .Map(
                dto => dto.DepartmentName,
                domain => domain.Department == null ? null : domain.Department.Name
            )
            .Map(dto => dto.CompanyId, domain => domain.LeaveStockBatch.CompanyId)
            .Map(
                dto => dto.CompanyCode,
                domain => domain.Company == null ? null : domain.Company.Code
            )
            .Map(
                dto => dto.CompanyName,
                domain => domain.Company == null ? null : domain.Company.Name
            )
            .Map(dto => dto.StoreId, domain => domain.LeaveStockBatch.StoreId)
            .Map(dto => dto.StoreCode, domain => domain.Store == null ? null : domain.Store.Code)
            .Map(dto => dto.StoreName, domain => domain.Store == null ? null : domain.Store.Name)
            .Map(dto => dto.CustomerGroupId, domain => domain.LeaveStockBatch.CustomerGroupId)
            .Map(
                dto => dto.CustomerGroupCode,
                domain => domain.CustomerGroup == null ? null : domain.CustomerGroup.Code
            )
            .Map(
                dto => dto.CustomerGroupName,
                domain => domain.CustomerGroup == null ? null : domain.CustomerGroup.Name
            )
            .Map(dto => dto.Status, domain => domain.LeaveStockBatch.Status)
            .Map(dto => dto.IsPrinted, domain => domain.LeaveStockBatch.IsPrinted)
            .Map(dto => dto.PrinterId, domain => domain.LeaveStockBatch.PrinterId)
            .Map(dto => dto.Printer, domain => domain.LeaveStockBatch.Printer)
            .Map(dto => dto.PrintedTime, domain => domain.LeaveStockBatch.PrintedTime)
            .Map(dto => dto.FinisherId, domain => domain.LeaveStockBatch.FinisherId)
            .Map(dto => dto.Finisher, domain => domain.LeaveStockBatch.Finisher)
            .Map(dto => dto.FinishedTime, domain => domain.LeaveStockBatch.FinishedTime)
            .Map(dto => dto.CancelerId, domain => domain.LeaveStockBatch.CancelerId)
            .Map(dto => dto.Canceler, domain => domain.LeaveStockBatch.Canceler)
            .Map(dto => dto.CanceledTime, domain => domain.LeaveStockBatch.CanceledTime)
            .Map(dto => dto.Remark, domain => domain.LeaveStockBatch.Remark)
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
            .Map(dto => dto.CreatorId, domain => domain.LeaveStockBatch.CreatorId)
            .Map(dto => dto.Creator, domain => domain.LeaveStockBatch.Creator)
            .Map(dto => dto.CreationTime, domain => domain.LeaveStockBatch.CreationTime)
            .Map(dto => dto.LastModifierId, domain => domain.LeaveStockBatch.LastModifierId)
            .Map(dto => dto.LastModifier, domain => domain.LeaveStockBatch.LastModifier)
            .Map(
                dto => dto.LastModificationTime,
                domain => domain.LeaveStockBatch.LastModificationTime
            )
            .Map(
                dto => dto.LeaveStockBatchWorkSteps,
                domain => domain.LeaveStockBatchWorkStepSummarys
            )
            .Map(
                dto => dto.LeaveStockBatchTrackings,
                domain => domain.LeaveStockBatchTrackingSummarys
            );

        config
            .ForType<LeaveStockBatchWorkStepSummary, LeaveStockBatchWorkStepDto>()
            .Map(dto => dto, domain => domain.LeaveStockBatchWorkStep)
            .Map(dto => dto.Sequence, domain => domain.WorkStep.Sequence)
            .Map(dto => dto.WorkStepCode, domain => domain.WorkStep.Code)
            .Map(dto => dto.WorkStepName, domain => domain.WorkStep.Name);

        config
            .ForType<LeaveStockBatchTrackingSummary, LeaveStockBatchTrackingDto>()
            .Map(dto => dto, domain => domain.LeaveStockBatchTracking)
            .Map(dto => dto.OutDepartmentName, domain => domain.OutDepartment.Name)
            .Map(dto => dto.InDepartmentName, domain => domain.InDepartment.Name)
            .Map(dto => dto.WorkStepName, domain => domain.WorkStep.Name)
            .Map(dto => dto.EmployeeName, domain => domain.Employee.Name);
    }
}
