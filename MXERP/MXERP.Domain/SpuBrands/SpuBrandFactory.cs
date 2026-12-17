using Snow.DependencyInjection;
using Snow.Exceptions;

namespace MXERP.Domain.SpuBrands;

[ScopedService]
public class SpuBrandFactory
{
    private readonly ISpuBrandRepository _repository;

    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="repository">品牌仓储</param>
    public SpuBrandFactory(ISpuBrandRepository repository)
    {
        _repository = repository ?? throw new ArgumentNullException(nameof(repository));
    }

    /// <summary>
    /// 创建品牌
    /// </summary>
    /// <param name="code">品牌代码</param>
    /// <param name="name">品牌名称</param>
    /// <param name="remark">备注(可空)</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>品牌聚合</returns>
    public async Task<SpuBrand> CreateAsync(string code, string name, string? remark, CancellationToken cancellationToken = default)
    {
        if (await _repository.IsExistByCodeExcludeIdAsync(code, null, cancellationToken))
        {
            throw new UserFriendlyException($"品牌代码{code}已存在!");
        }

        return new SpuBrand(code, name, remark);
    }
}
