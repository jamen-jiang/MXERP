using Mapster;
using MXERP.Application.ExternalLeaveStockOrders;
using MXERP.Application.ExternalLeaveStockOrders.Queries;
using MXERP.Application.Summarys;

namespace MXERP.Application.Mapster;

/// <summary>
/// 外部出库单映射配置: 把 <see cref="ExternalLeaveStockOrderSummary"/> 的扁平行摊平成 <see cref="ExternalLeaveStockOrderDto"/>
/// <para>门店/公司/销售产品/产品/供应商均由视图按 LEFT JOIN 结果给出标量列; 工序跟踪与审计日志由查询服务批量回填。</para>
/// </summary>
public sealed class ExternalLeaveStockOrderRegister : IRegister
{
    /// <inheritdoc />
    public void Register(TypeAdapterConfig config)
    {
        config
            .ForType<ExternalLeaveStockOrderSummary, ExternalLeaveStockOrderDto>()
            .Map(dto => dto, domain => domain.ExternalLeaveStockOrder)
            .Map(dto => dto.StoreCode, domain => domain.Store.Code)
            .Map(dto => dto.StoreName, domain => domain.Store.Name)
            .Map(dto => dto.CustomerGroupCode, domain => domain.CustomerGroup.Code)
            .Map(dto => dto.CustomerGroupName, domain => domain.CustomerGroup.Name)
            .Map(dto => dto.SalesSpuCode, domain => domain.SalesSpu.Code)
            .Map(dto => dto.SalesSpuName, domain => domain.SalesSpu.Name)
            .Map(dto => dto.SalesSpuDescription, domain => domain.SalesSpu.Description)
            .Map(dto => dto.SalesSpuPacketInfo, domain => domain.SalesSpu.BulkOrderPacketInfo)
            .Map(dto => dto.SpuCode, domain => domain.SpuSummary.Spu.Code)
            .Map(dto => dto.SpuName, domain => domain.SpuSummary.Spu.Name)
            .Map(dto => dto.SpuDescription, domain => domain.SpuSummary.Spu.Description)
            .Map(dto => dto.SupplierCode, domain => domain.SpuSummary.Supplier.Code)
            .Map(dto => dto.SupplierName, domain => domain.SpuSummary.Supplier.Name)
            .Map(dto => dto.SupplierNumber, domain => domain.SpuSummary.Supplier.Number)
            .Map(
                dto => dto.ExternalLeaveStockOrderTrackings,
                domain => domain.ExternalLeaveStockOrderTrackingSummarys
            )
            .Map(dto => dto.AuditLogs, domain => domain.AuditLogs);

        config
            .ForType<ExternalLeaveStockOrderTrackingSummary, ExternalLeaveStockOrderTrackingDto>()
            .Map(dto => dto, domain => domain.ExternalLeaveStockOrderTracking)
            .Map(dto => dto.OutDepartmentName, domain => domain.OutDepartment.Name)
            .Map(dto => dto.InDepartmentName, domain => domain.InDepartment.Name)
            .Map(dto => dto.WorkStepName, domain => domain.WorkStep.Name)
            .Map(dto => dto.EmployeeName, domain => domain.Employee.Name);
    }
}
