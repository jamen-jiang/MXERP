using Mapster;
using MXERP.Application.PackingSlips.Queries;
using MXERP.Application.Summarys;
using Snow.DependencyInjection;

using MXERP.Application.PackingSlips;

namespace MXERP.Application.Mapster;

/// <summary>
/// 装箱单映射配置: 视图 -> DTO
/// </summary>
/// <remarks>
/// 对应 Java PackingSlipQueryMapper.xml 的 ResultMap: 门店四列取左连接结果, 其余取装箱单本身。
/// 逐字段显式映射(而不是依赖同名约定), 因为源类型是视图, 字段名与 DTO 不同名。
/// </remarks>
public sealed class PackingSlipRegister : IRegister
{
    /// <inheritdoc />
    public void Register(TypeAdapterConfig config)
    {
        config
            .ForType<PackingSlipSummary, PackingSlipDto>()
            .Map(dto => dto, domain => domain.PackingSlip)
            .Map(dto => dto.StoreCode, domain => domain.Store.Code)
            .Map(dto => dto.StoreName, domain => domain.Store.Name)
            .Map(dto => dto.StoreCityCode, domain => domain.Store.CityCode)
            .Map(dto => dto.StoreCityName, domain => domain.Store.CityName);
    }
}
