using Mapster;
using MXERP.Application.AuditLogs.Queries;
using MXERP.Application.PurchaseOrders;
using MXERP.Application.PurchaseOrders.Queries;
using MXERP.Application.Summarys;
using AuditLogEntity = MXERP.Domain.AuditLogs.AuditLog;

namespace MXERP.Application.Mapster;

/// <summary>
/// 采购单 Summary 到响应 DTO 的映射。
/// </summary>
public sealed class PurchaseOrderRegister : IRegister
{
    /// <inheritdoc />
    public void Register(TypeAdapterConfig config)
    {
        config
            .ForType<PurchaseOrderSummary, PurchaseOrderDto>()
            .Map(dest => dest, src => src)
            .Map(dest => dest, src => src.PurchaseOrder)
            .Map(dest => dest.Number, src => src.PurchaseOrder.Number)
            .Map(
                dest => dest.CompanyCode,
                src => src.Company == null ? string.Empty : src.Company.Code
            )
            .Map(
                dest => dest.CompanyName,
                src => src.Company == null ? string.Empty : src.Company.Name
            )
            .Map(dest => dest.CompanyShortName, src => src.Company.ShortName)
            .Map(dest => dest.CompanyTelephone, src => src.Company.Telephone)
            .Map(dest => dest.CompanyFax, src => src.Company.Fax)
            .Map(dest => dest.CompanyAddress, src => src.Company.Address)
            .Map(dest => dest.PositionCategory, src => src.Position.Category)
            .Map(dest => dest.PositionCode, src => src.PositionCode)
            .Map(dest => dest.SupplierCode, src => src.Supplier.Code)
            .Map(dest => dest.SupplierName, src => src.Supplier.Name)
            .Map(dest => dest.SupplierTelephone, src => src.Supplier.Telephone)
            .Map(dest => dest.SupplierFax, src => src.Supplier.Fax)
            .Map(dest => dest.SupplierContactPerson, src => src.Supplier.ContactPerson)
            .Map(dest => dest.SupplierAddress, src => src.Supplier.Address)
            .Map(dest => dest.SkuItems, src => src.SkuItems)
            .Map(
                dto => dto.RelationNumber,
                domain =>
                    string.Join(
                        ',',
                        domain
                            .PurchaseOrderItemSummarys.SelectMany(s =>
                                s.PurchaseOrderItem.PurchaseOrderRelations
                            )
                            .Select(s => s.RelationNumber)
                            .Distinct()
                    )
            )
            .Map(dto => dto.AuditLogs, domain => domain.AuditLogs);

        config
            .ForType<PurchaseOrderItemSummary, PurchaseOrderItemDto>()
            .Map(dest => dest, src => src)
            .Map(dest => dest, src => src.PurchaseOrderItem)
            .Map(dest => dest.Price, src => src.PurchaseOrderItem.Price ?? 0m)
            .Map(dest => dest.TaxRate, src => src.PurchaseOrderItem.TaxRate);
    }
}
