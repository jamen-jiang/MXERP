using Mapster;
using MXERP.Application.SalesForecasts.Queries;
using MXERP.Application.Summarys;

namespace MXERP.Application.SalesForecasts;

/// <summary>
/// 销售预估 Summary 与查询响应映射。
/// </summary>
public sealed class SalesForecastRegister : IRegister
{
    /// <inheritdoc />
    public void Register(TypeAdapterConfig config)
    {
        config.ForType<SalesForecastSummary, SalesForecastDto>()
            .Map(dest => dest, src => src.SalesForecast)
            .Map(dest => dest.DepartmentCode, src => src.Department == null ? string.Empty : src.Department.Code)
            .Map(dest => dest.DepartmentNumberCode, src => src.Department == null ? null : src.Department.NumberCode)
            .Map(dest => dest.DepartmentName, src => src.Department == null ? string.Empty : src.Department.Name)
            .Map(dest => dest.CustomerCode, src => src.CustomerGroup == null ? null : src.CustomerGroup.Code)
            .Map(dest => dest.CustomerName, src => src.CustomerGroup == null ? null : src.CustomerGroup.Name)
            .Map(dest => dest.Items, src => src.SalesForecastItemSummarys);

        config.ForType<SalesForecastItemSummary, SalesForecastItemDto>()
            .Map(dest => dest, src => src.SalesForecastItem);
    }
}
