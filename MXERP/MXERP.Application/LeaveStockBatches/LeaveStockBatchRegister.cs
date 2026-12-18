using Mapster;
using MXERP.Application.LeaveStockBatches.Queries;
using MXERP.Application.Summarys;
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
        config
            .ForType<LeaveStockBatchSummary, LeaveStockBatchDto>()
            .Map(dto => dto, domain => domain.LeaveStockBatch)
            .Map(dto => dto.DepartmentCode, domain => domain.Department.Code)
            .Map(dto => dto.DepartmentName, domain => domain.Department.Name)
            .Map(dto => dto.StoreCode, domain => domain.Store.Code)
            .Map(dto => dto.StoreName, domain => domain.Store.Name)
            .Map(dto => dto.CompanyCode, domain => domain.Company == null ? null : domain.Company.Code)
            .Map(dto => dto.CompanyName, domain => domain.Company == null ? null : domain.Company.Name)
            .Map(dto => dto.CustomerGroupCode, domain => domain.CustomerGroup == null ? null : domain.CustomerGroup.Code)
            .Map(dto => dto.CustomerGroupName, domain => domain.CustomerGroup == null ? null : domain.CustomerGroup.Name)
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
