using Mapster;
using MXERP.Application.LeaveStockBatches.Queries;
using MXERP.Application.Views;
using Snow.DependencyInjection;

namespace MXERP.Application.LeaveStockBatches;

/// <summary>
/// 出库批次 Summary 与查询响应映射。
/// </summary>
public sealed class LeaveStockBatchRegister : IRegister
{
    /// <inheritdoc />
    public void Register(TypeAdapterConfig config)
    {
        config.ForType<LeaveStockBatchSummary, LeaveStockBatchDto>()
            .Map(dest => dest.Id, src => src.LeaveStockBatch.Id)
            .Map(dest => dest.ProductType, src => src.LeaveStockBatch.ProductType)
            .Map(dest => dest.LeaveStockPlanId, src => src.LeaveStockBatch.LeaveStockPlanId)
            .Map(dest => dest.Number, src => src.LeaveStockBatch.Number)
            .Map(dest => dest.PurchaseBatchId, src => src.LeaveStockBatch.PurchaseBatchId)
            .Map(dest => dest.PurchaseBatchNumber, src => src.LeaveStockBatch.PurchaseBatchNumber)
            .Map(dest => dest.RelationType, src => src.LeaveStockBatch.RelationType)
            .Map(dest => dest.RelationId, src => src.LeaveStockBatch.RelationId)
            .Map(dest => dest.RelationItemId, src => src.LeaveStockBatch.RelationItemId)
            .Map(dest => dest.RelationNumber, src => src.LeaveStockBatch.RelationNumber)
            .Map(dest => dest.RelationCustomerOrderNumber, src => src.LeaveStockBatch.RelationCustomerOrderNumber)
            .Map(dest => dest.RelationCustomerPONumber, src => src.LeaveStockBatch.RelationCustomerPONumber)
            .Map(dest => dest.RelationOrderRef, src => src.LeaveStockBatch.RelationOrderRef)
            .Map(dest => dest.DepartmentId, src => src.LeaveStockBatch.DepartmentId)
            .Map(dest => dest.DepartmentCode, src => src.Department == null ? null : src.Department.Code)
            .Map(dest => dest.DepartmentName, src => src.Department == null ? null : src.Department.Name)
            .Map(dest => dest.StoreId, src => src.LeaveStockBatch.StoreId)
            .Map(dest => dest.StoreCode, src => src.Store == null ? null : src.Store.Code)
            .Map(dest => dest.StoreName, src => src.Store == null ? null : src.Store.Name)
            .Map(dest => dest.CompanyId, src => src.LeaveStockBatch.CompanyId)
            .Map(dest => dest.CompanyCode, src => src.Company == null ? null : src.Company.Code)
            .Map(dest => dest.CompanyName, src => src.Company == null ? null : src.Company.Name)
            .Map(dest => dest.SalesSpuId, src => src.LeaveStockBatchItemSummary == null || src.LeaveStockBatchItemSummary.SalesSpu == null ? (long?)null : src.LeaveStockBatchItemSummary.SalesSpu.Id)
            .Map(dest => dest.SalesSpuCode, src => src.LeaveStockBatchItemSummary == null || src.LeaveStockBatchItemSummary.SalesSpu == null ? null : src.LeaveStockBatchItemSummary.SalesSpu.Code)
            .Map(dest => dest.SalesSpuName, src => src.LeaveStockBatchItemSummary == null || src.LeaveStockBatchItemSummary.SalesSpu == null ? null : src.LeaveStockBatchItemSummary.SalesSpu.Name)
            .Map(dest => dest.SalesSpuDescription, src => src.LeaveStockBatchItemSummary == null || src.LeaveStockBatchItemSummary.SalesSpu == null ? null : src.LeaveStockBatchItemSummary.SalesSpu.Description)
            .Map(dest => dest.SalesSpuPacketInfo, src => src.LeaveStockBatchItemSummary == null || src.LeaveStockBatchItemSummary.SalesSpu == null ? null : src.LeaveStockBatchItemSummary.SalesSpu.BulkOrderPacketInfo)
            .Map(dest => dest.CustomerSpuId, src => src.LeaveStockBatchItemSummary == null || src.LeaveStockBatchItemSummary.CustomerSpu == null ? (long?)null : src.LeaveStockBatchItemSummary.CustomerSpu.Id)
            .Map(dest => dest.CustomerSpuCode, src => src.LeaveStockBatchItemSummary == null || src.LeaveStockBatchItemSummary.CustomerSpu == null ? null : src.LeaveStockBatchItemSummary.CustomerSpu.Code)
            .Map(dest => dest.CustomerSpuBagNumber, src => src.LeaveStockBatchItemSummary == null || src.LeaveStockBatchItemSummary.CustomerSpu == null ? null : src.LeaveStockBatchItemSummary.CustomerSpu.BagNumber)
            .Map(dest => dest.SpuCode, src => src.LeaveStockBatchItemSummary == null || src.LeaveStockBatchItemSummary.Spu == null ? null : src.LeaveStockBatchItemSummary.Spu.Code)
            .Map(dest => dest.WarehouseCode, src => src.LeaveStockBatchItemSummary == null || src.LeaveStockBatchItemSummary.Warehouse == null ? null : src.LeaveStockBatchItemSummary.Warehouse.Code)
            .Map(dest => dest.Qty, src => src.LeaveStockBatch.Qty)
            .Map(dest => dest.LeaveStockQty, src => src.LeaveStockBatch.LeaveStockQty)
            .Map(dest => dest.BillingQty, src => src.LeaveStockBatch.BillingQty)
            .Map(dest => dest.Status, src => src.LeaveStockBatch.Status)
            .Map(dest => dest.IsPrinted, src => src.LeaveStockBatch.IsPrinted)
            .Map(dest => dest.Remark, src => src.LeaveStockBatch.Remark)
            .Map(dest => dest.Finisher, src => src.LeaveStockBatch.Finisher)
            .Map(dest => dest.FinishedTime, src => src.LeaveStockBatch.FinishedTime)
            .Map(dest => dest.CreationTime, src => src.LeaveStockBatch.CreationTime)
            .Map(dest => dest.Creator, src => src.LeaveStockBatch.Creator)
            .Map(dest => dest.LastModificationTime, src => src.LeaveStockBatch.LastModificationTime)
            .Map(dest => dest.LastModifier, src => src.LeaveStockBatch.LastModifier)
            .Map(dest => dest.SkuInfos, src => src.LeaveStockBatchItemViews)
            .Map(dest => dest.LeaveStockBatchWorkSteps, src => src.LeaveStockBatchWorkStepViews)
            .Map(dest => dest.LeaveStockBatchTrackings, src => src.LeaveStockBatchTrackingViews)
            .Map(dest => dest.AuditLogs, src => src.AuditLogs);

        config.ForType<LeaveStockBatchItemSummary, LeaveStockBatchItemDto>()
            .Map(dest => dest.Id, src => src.LeaveStockBatchItem.Id)
            .Map(dest => dest.LeaveStockBatchId, src => src.LeaveStockBatchItem.LeaveStockBatchId ?? 0)
            .Map(dest => dest.RelationItemId, src => src.LeaveStockBatchItem.RelationItemId)
            .Map(dest => dest.SkuId, src => src.LeaveStockBatchItem.SkuId)
            .Map(dest => dest.SpuId, src => src.LeaveStockBatchItem.SpuId)
            .Map(dest => dest.SpuCode, src => src.Spu == null ? null : src.Spu.Code)
            .Map(dest => dest.SpuName, src => src.Spu == null ? null : src.Spu.Name)
            .Map(dest => dest.SpuDescription, src => src.Spu == null ? null : src.Spu.Description)
            .Map(dest => dest.SupplierId, src => src.Spu == null ? (long?)null : src.Spu.SupplierId)
            .Map(dest => dest.SupplierCode, src => src.Supplier == null ? null : src.Supplier.Code)
            .Map(dest => dest.SupplierName, src => src.Supplier == null ? null : src.Supplier.Name)
            .Map(dest => dest.WarehouseId, src => src.LeaveStockBatchItem.WarehouseId)
            .Map(dest => dest.WarehouseCode, src => src.Warehouse == null ? null : src.Warehouse.Code)
            .Map(dest => dest.WarehouseName, src => src.Warehouse == null ? null : src.Warehouse.Name)
            .Map(dest => dest.Qty, src => src.LeaveStockBatchItem.Qty)
            .Map(dest => dest.LeaveStockQty, src => src.LeaveStockBatchItem.LeaveStockQty)
            .Map(dest => dest.SpecAttributes, src => src.LeaveStockBatchItem.SpecAttributes)
            .Map(dest => dest.OtherAttributes, src => src.LeaveStockBatchItem.OtherAttributes)
            .Map(dest => dest.SalesSpuId, src => src.LeaveStockBatchItem.SalesSpuId)
            .Map(dest => dest.SalesSpuCode, src => src.LeaveStockBatchItem.SalesSpuCode)
            .Map(dest => dest.SalesSpuName, src => src.SalesSpu == null ? null : src.SalesSpu.Name)
            .Map(dest => dest.SalesSpuDescription, src => src.SalesSpu == null ? null : src.SalesSpu.Description)
            .Map(dest => dest.CustomerSpuId, src => src.LeaveStockBatchItem.CustomerSpuId)
            .Map(dest => dest.CustomerSpuCode, src => src.LeaveStockBatchItem.CustomerSpuCode)
            .Map(dest => dest.CustomerSpuBagNumber, src => src.CustomerSpu == null ? null : src.CustomerSpu.BagNumber)
            .Map(dest => dest.BrandId, src => src.CustomerSpu == null ? (long?)null : src.CustomerSpu.BrandId)
            .Map(dest => dest.BrandCode, src => src.Brand == null ? null : src.Brand.Code)
            .Map(dest => dest.BrandName, src => src.Brand == null ? null : src.Brand.Name);

        config.ForType<LeaveStockBatchWorkStepSummary, LeaveStockBatchWorkStepDto>()
            .Map(dest => dest.Id, src => src.LeaveStockBatchWorkStep.Id)
            .Map(dest => dest.LeaveStockBatchId, src => src.LeaveStockBatchWorkStep.LeaveStockBatchId ?? 0)
            .Map(dest => dest.WorkStepId, src => src.LeaveStockBatchWorkStep.WorkStepId)
            .Map(dest => dest.Sequence, src => src.WorkStep == null ? 0 : src.WorkStep.Sequence)
            .Map(dest => dest.WorkStepCode, src => src.WorkStep == null ? string.Empty : src.WorkStep.Code)
            .Map(dest => dest.WorkStepName, src => src.WorkStep == null ? string.Empty : src.WorkStep.Name);

        config.ForType<LeaveStockBatchTrackingSummary, LeaveStockBatchTrackingDto>()
            .Map(dest => dest.Id, src => src.LeaveStockBatchTracking.Id)
            .Map(dest => dest.LeaveStockBatchId, src => src.LeaveStockBatchTracking.LeaveStockBatchId ?? 0)
            .Map(dest => dest.OutDepartmentId, src => src.LeaveStockBatchTracking.OutDepartmentId)
            .Map(dest => dest.OutDepartmentName, src => src.OutDepartment == null ? string.Empty : src.OutDepartment.Name)
            .Map(dest => dest.InDepartmentId, src => src.LeaveStockBatchTracking.InDepartmentId)
            .Map(dest => dest.InDepartmentName, src => src.InDepartment == null ? string.Empty : src.InDepartment.Name)
            .Map(dest => dest.WorkStepId, src => src.LeaveStockBatchTracking.WorkStepId)
            .Map(dest => dest.WorkStepName, src => src.WorkStep == null ? null : src.WorkStep.Name)
            .Map(dest => dest.Reason, src => src.LeaveStockBatchTracking.Reason)
            .Map(dest => dest.EmployeeId, src => src.LeaveStockBatchTracking.EmployeeId)
            .Map(dest => dest.EmployeeName, src => src.Employee == null ? string.Empty : src.Employee.Name)
            .Map(dest => dest.CreationTime, src => src.LeaveStockBatchTracking.CreationTime);
    }
}
