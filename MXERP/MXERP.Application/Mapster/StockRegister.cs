using Mapster;
using MXERP.Application.Common.Dtos;
using MXERP.Application.Stocks;
using MXERP.Application.Stocks.Queries;
using MXERP.Application.Summarys;

namespace MXERP.Application.Mapster;

/// <summary>
/// 库存映射配置
/// </summary>
public sealed class StockRegister : IRegister
{
    /// <inheritdoc />
    public void Register(TypeAdapterConfig config)
    {
        config.ForType<StockSummary, StockDto>().Map(dest => dest, src => src.Stock);
        config.ForType<StockSummary, SkuInfoDto>().Map(dest => dest, src => src.Stock);
    }
}
