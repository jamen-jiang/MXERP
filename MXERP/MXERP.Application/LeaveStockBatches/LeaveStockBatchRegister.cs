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
        config
            .ForType<LeaveStockBatchSummary, LeaveStockBatchDto>()
            .Map(dto => dto, domain => domain.LeaveStockBatch)
            .Map(dto => dto.DepartmentCode, domain => domain.Department.Code)
            .Map(dto => dto.DepartmentName, domain => domain.Department.Name)
            .Map(dto => dto.StoreCode, domain => domain.Store.Code)
            .Map(dto => dto.StoreName, domain => domain.Store.Name)
            .Map(dto => dto.CompanyCode, domain => domain.Company.Code)
            .Map(dto => dto.CompanyName, domain => domain.Company.Name)
            .Map(dto => dto.SalesSpuId, domain => domain.LeaveStockBatchItemSummary.SalesSpu.Id)
            .Map(dto => dto.SalesSpuCode, domain => domain.LeaveStockBatchItemSummary.SalesSpu.Code)
            .Map(dto => dto.SalesSpuName, domain => domain.LeaveStockBatchItemSummary.SalesSpu.Name)
            .Map(
                dto => dto.CustomerSpuId,
                domain => domain.LeaveStockBatchItemSummary.CustomerSpu.Id
            )
            .Map(
                dto => dto.CustomerSpuCode,
                domain => domain.LeaveStockBatchItemSummary.CustomerSpu.Code
            )
            .Map(
                dto => dto.CustomerSpuBagNumber,
                domain => domain.LeaveStockBatchItemSummary.CustomerSpu.BagNumber
            )
            .Map(
                dto => dto.SalesSpuDescription,
                domain => domain.LeaveStockBatchItemSummary.SalesSpu.Description
            )
            .Map(
                dto => dto.SpuCode,
                domain => domain.LeaveStockBatchItemSummary.SkuSummary.Spu.Code
            )
            .Map(
                dto => dto.WarehouseCode,
                domain => domain.LeaveStockBatchItemSummary.Warehouse.Code
            )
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
