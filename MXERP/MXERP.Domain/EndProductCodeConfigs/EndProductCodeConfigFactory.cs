using MXERP.Domain.Common.Enums;
using Snow.DependencyInjection;
using Snow.Exceptions;

namespace MXERP.Domain.EndProductCodeConfigs;

[ScopedService]
public class EndProductCodeConfigFactory
{
    private readonly IEndProductCodeConfigRepository _repository;

    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="repository">成品代码配置仓储</param>
    public EndProductCodeConfigFactory(IEndProductCodeConfigRepository repository)
    {
        _repository = repository ?? throw new ArgumentNullException(nameof(repository));
    }

    /// <summary>
    /// 创建配置
    /// </summary>
    /// <param name="category">分类(Total / Inactive)</param>
    /// <param name="spuId">产品Id</param>
    /// <param name="degreesType">度数类型(+/- 正散 / -/- 负散)</param>
    /// <param name="sort">排序(可空)</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>配置聚合</returns>
    public async Task<EndProductCodeConfig> CreateAsync(string category, long spuId, string degreesType, int? sort, CancellationToken cancellationToken = default)
    {
        degreesType = degreesType.ToEnumValue<DegreesTypeEnum>("度数类型");
        if (await _repository.IsExistBySpuIdAndDegreesTypeExcludeIdAsync(spuId, degreesType, null, cancellationToken))
        {
            throw new UserFriendlyException($"产品Id {spuId} {degreesType} 已存在!");
        }

        return new EndProductCodeConfig(category, spuId, degreesType, sort);
    }
}
