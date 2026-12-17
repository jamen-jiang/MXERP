using Mapster;
using MXERP.Application.PurchaseRequisitionOrders.Queries;
using MXERP.Application.Summarys;
using MXERP.Domain.Works;

namespace MXERP.Application.PurchaseRequisitionOrders;

/// <summary>
/// 申购单 Summary 到响应 DTO 的映射。
/// </summary>
public sealed class PurchaseRequisitionOrderRegister : IRegister
{
    /// <inheritdoc />
    public void Register(TypeAdapterConfig config)
    {
        config
            .ForType<PurchaseRequisitionOrderSummary, PurchaseRequisitionOrderDto>()
            .Map(dest => dest, src => src)
            .Map(dest => dest, src => src.PurchaseRequisitionOrder)
            .Map(
                dest => dest.DepartmentCode,
                src => src.Department == null ? string.Empty : src.Department.Code
            )
            .Map(
                dest => dest.DepartmentNumberCode,
                src => src.Department == null ? null : src.Department.NumberCode
            )
            .Map(
                dest => dest.DepartmentName,
                src => src.Department == null ? string.Empty : src.Department.Name
            )
            .Map(
                dest => dest.CompanyCode,
                src => src.Company == null ? string.Empty : src.Company.Code
            )
            .Map(
                dest => dest.CompanyName,
                src => src.Company == null ? string.Empty : src.Company.Name
            )
            .Map(
                dest => dest.PurchaseRequisitionOrderItems,
                src => src.PurchaseRequisitionOrderItemSummarys
            )
            .Map(dest => dest.Work, src => src.Work)
            .Map(dest => dest.AuditLogs, src => src.AuditLogs);

        config
            .ForType<PurchaseRequisitionOrderItemSummary, PurchaseRequisitionOrderItemDto>()
            .Map(dto => dto, domain => domain)
            .Map(dto => dto, domain => domain.PurchaseRequisitionOrderItem)
            .Map(dto => dto.SpuCode, domain => domain.SkuSummary.Spu.Code)
            .Map(dto => dto.SpuName, domain => domain.SkuSummary.Spu.Name)
            .Map(dto => dto.SupplierId, domain => domain.SkuSummary.Supplier.Id)
            .Map(dto => dto.SupplierCode, domain => domain.SkuSummary.Supplier.Code)
            .Map(dto => dto.SupplierName, domain => domain.SkuSummary.Supplier.Name);
    }
}
