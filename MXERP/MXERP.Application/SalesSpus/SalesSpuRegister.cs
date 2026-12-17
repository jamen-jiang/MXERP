using Mapster;
using MXERP.Application.SalesSpus.Queries;
using MXERP.Application.Summarys;

namespace MXERP.Application.SalesSpus;

/// <summary>
/// 销售产品映射配置: 视图投影 -> 响应
/// </summary>
public sealed class SalesSpuRegister : IRegister
{
    /// <inheritdoc />
    public void Register(TypeAdapterConfig config)
    {
        config
            .ForType<SalesSpuSummary, SalesSpuDto>()
            .Map(dto => dto, domain => domain)
            .Map(dto => dto, domain => domain.SalesSpu)
            .Map(dto => dto.CompanyCode, domain => domain.CompanySummary.Company.Code)
            .Map(dto => dto.CompanyName, domain => domain.CompanySummary.Company.Name)
            .Map(dto => dto.CurrencyCode, domain => domain.CompanySummary.Currency.Code)
            .Map(dto => dto.SalesSpuAssignItems, domain => domain.SalesSpuAssignItemSummarys)
            .Map(dto => dto.SalesSpuWorkSteps, domain => domain.SalesSpuWorkStepSummarys);

        config
            .ForType<SalesSpuAssignItemSummary, SalesSpuAssignItemDto>()
            .Map(dto => dto, domain => domain.SalesSpuAssignItem)
            .Map(dto => dto.SpuCode, domain => domain.SpuSummary.Spu.Code)
            .Map(dto => dto.SpuName, domain => domain.SpuSummary.Spu.Name)
            .Map(dto => dto.SpuDescription, domain => domain.SpuSummary.Spu.Description)
            .Map(dto => dto.SupplierId, domain => domain.SpuSummary.Supplier.Id)
            .Map(dto => dto.SupplierCode, domain => domain.SpuSummary.Supplier.Code)
            .Map(dto => dto.SupplierName, domain => domain.SpuSummary.Supplier.Name)
            .Map(dto => dto.WarehouseCode, domain => domain.Warehouse.Code)
            .Map(dto => dto.WarehouseName, domain => domain.Warehouse.Name);

        config
            .ForType<SalesSpuWorkStepSummary, SalesSpuWorkStepDto>()
            .Map(dto => dto, domain => domain.SalesSpuWorkStep)
            .Map(dto => dto.Sequence, domain => domain.WorkStep.Sequence)
            .Map(dto => dto.WorkStepCode, domain => domain.WorkStep.Code)
            .Map(dto => dto.WorkStepName, domain => domain.WorkStep.Name);
        config
            .ForType<SalesSpuSpecificInfoSummary, SalesSpuSpecificInfoDto>()
            .Map(dto => dto, domain => domain)
            .Map(dto => dto, domain => domain.SalesSpu)
            .Map(dto => dto, domain => domain.SalesSpuAssignItem)
            .Map(dto => dto.CompanyCode, domain => domain.CompanySummary.Company.Code)
            .Map(dto => dto.CompanyName, domain => domain.CompanySummary.Company.Name)
            .Map(dto => dto.CurrencyCode, domain => domain.CompanySummary.Currency.Code)
            .Map(dto => dto.SpuCode, domain => domain.SpuSummary.Spu.Code)
            .Map(dto => dto.SpuName, domain => domain.SpuSummary.Spu.Name)
            .Map(dto => dto.SpuDescription, domain => domain.SpuSummary.Spu.Description)
            .Map(dto => dto.WarehouseCode, domain => domain.Warehouse.Code)
            .Map(dto => dto.WarehouseName, domain => domain.Warehouse.Name)
            .Map(dto => dto.SalesSpuWorkSteps, domain => domain.SalesSpuWorkStepSummarys);

        config
            .ForType<SalesSpuRoutingSummary, SalesSpuRoutingDto>()
            .Map(dest => dest.Id, src => src.SalesSpuRouting.Id)
            .Map(dest => dest.SalesSpuId, src => src.SalesSpuRouting.SalesSpuId)
            .Map(dest => dest.SpuId, src => src.SalesSpuRouting.SpuId)
            .Map(dest => dest.SpuCode, src => src.Spu == null ? string.Empty : src.Spu.Code)
            .Map(dest => dest.SpuName, src => src.Spu == null ? string.Empty : src.Spu.Name)
            .Map(dest => dest.RoutingId, src => src.SalesSpuRouting.RoutingId)
            .Map(
                dest => dest.RoutingCode,
                src => src.Routing == null ? string.Empty : src.Routing.Code
            )
            .Map(
                dest => dest.RoutingName,
                src => src.Routing == null ? string.Empty : src.Routing.Name
            );
    }
}
