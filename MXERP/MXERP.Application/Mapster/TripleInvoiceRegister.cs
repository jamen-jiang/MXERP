using Mapster;
using MXERP.Application.Summarys;
using MXERP.Application.TripleInvoices.Queries;

using MXERP.Application.TripleInvoices;

namespace MXERP.Application.Mapster;

/// <summary>
/// 三联发票查询映射: 把三联发票视图摊平成 <see cref="TripleInvoiceDto"/>
/// <para>各维表左连接缺失时按旧查询逻辑回填空串或 null。</para>
/// </summary>
public sealed class TripleInvoiceRegister : IRegister
{
    /// <inheritdoc />
    public void Register(TypeAdapterConfig config)
    {
        config
            .ForType<TripleInvoiceSummary, TripleInvoiceDto>()
            .Map(dto => dto, domain => domain.TripleInvoice)
            .Map(dto => dto.StoreCode, domain => domain.Store.Code)
            .Map(dto => dto.StoreName, domain => domain.Store.Name)
            .Map(dto => dto.CustomerGroupCode, domain => domain.CustomerGroup.Code)
            .Map(dto => dto.CustomerGroupName, domain => domain.CustomerGroup.Name)
            .Map(dto => dto.SalesSpuCodeR, domain => domain.SalesSpuR.Code)
            .Map(dto => dto.SalesSpuNameR, domain => domain.SalesSpuR.Name)
            .Map(dto => dto.SalesSpuDescriptionR, domain => domain.SalesSpuR.Description)
            .Map(dto => dto.SalesSpuPacketInfoR, domain => domain.SalesSpuR.RetailOrderPacketInfo)
            .Map(dto => dto.CustomerSpuCodeR, domain => domain.CustomerSpuR.Code)
            .Map(dto => dto.CustomerSpuBagNumberR, domain => domain.CustomerSpuR.BagNumber)
            .Map(dto => dto.BrandCodeR, domain => domain.BrandR.Code)
            .Map(dto => dto.BrandNameR, domain => domain.BrandR.Name)
            .Map(dto => dto.SpuCodeR, domain => domain.SpuR.Code)
            .Map(dto => dto.SpuNameR, domain => domain.SpuR.Name)
            .Map(dto => dto.SupplierCodeR, domain => domain.SupplierR.Code)
            .Map(dto => dto.WarehouseCodeR, domain => domain.WarehouseR.Code)
            .Map(dto => dto.SalesSpuCodeL, domain => domain.SalesSpuL.Code)
            .Map(dto => dto.SalesSpuNameL, domain => domain.SalesSpuL.Name)
            .Map(dto => dto.SalesSpuDescriptionL, domain => domain.SalesSpuL.Description)
            .Map(dto => dto.SalesSpuPacketInfoL, domain => domain.SalesSpuL.RetailOrderPacketInfo)
            .Map(dto => dto.CustomerSpuCodeL, domain => domain.CustomerSpuL.Code)
            .Map(dto => dto.CustomerSpuBagNumberL, domain => domain.CustomerSpuL.BagNumber)
            .Map(dto => dto.BrandCodeL, domain => domain.BrandL.Code)
            .Map(dto => dto.BrandNameL, domain => domain.BrandL.Name)
            .Map(dto => dto.SpuCodeL, domain => domain.SpuL.Code)
            .Map(dto => dto.SpuNameL, domain => domain.SpuL.Name)
            .Map(dto => dto.SupplierCodeL, domain => domain.SupplierL.Code)
            .Map(dto => dto.WarehouseCodeL, domain => domain.WarehouseL.Code);
    }
}
