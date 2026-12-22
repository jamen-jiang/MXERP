using Mapster;
using MXERP.Application.Common.Dtos;
using MXERP.Application.SalesSkus.Queries;
using MXERP.Application.Summarys;
using Snow.DependencyInjection;

using MXERP.Application.SalesSkus;

namespace MXERP.Application.Mapster;

/// <summary>
/// 销售SKU映射配置
/// </summary>
public sealed class SalesSkuRegister : IRegister
{
    /// <inheritdoc />
    public void Register(TypeAdapterConfig config)
    {
        config
            .ForType<SalesSkuSummary, SalesSkuDto>()
            .Map(dest => dest, src => src.SalesSku)
            .Map(dest => dest.CustomerGroupCode, src => src.CustomerGroup.Code)
            .Map(dest => dest.CustomerGroupName, src => src.CustomerGroup.Name)
            .Map(dest => dest.SalesSpuCode, src => src.SalesSpu.Code)
            .Map(dest => dest.SalesSpuName, src => src.SalesSpu.Name)
            .Map(dest => dest.SalesSpuDescription, src => src.SalesSpu.Description)
            .Map(dest => dest.SalesSpuAttributes, src => src.SalesSpu.Attributes);
    }
}
