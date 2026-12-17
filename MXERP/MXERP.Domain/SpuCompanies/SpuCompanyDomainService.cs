using Snow.DependencyInjection;

namespace MXERP.Domain.SpuCompanies;

[ScopedService]
public class SpuCompanyDomainService
{
    private readonly ISpuCompanyRepository _repository;

    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="repository">产品公司关联仓储</param>
    public SpuCompanyDomainService(ISpuCompanyRepository repository)
    {
        _repository = repository ?? throw new ArgumentNullException(nameof(repository));
    }

    /// <summary>
    /// 生成产品公司关联的变更集合(新增 / 删除)
    /// </summary>
    /// <param name="spuId">产品Id</param>
    /// <param name="companyIds">公司Id集合(可空)</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>新增与删除的产品公司关联</returns>
    public async Task<SpuCompanyGenerateResult> CreateAsync(long spuId, IReadOnlyCollection<long>? companyIds, CancellationToken cancellationToken = default)
    {
        List<SpuCompany> removedSpuCompanies = await _repository.GetBySpuIdAsync(spuId, cancellationToken);
        foreach (SpuCompany spuCompany in removedSpuCompanies)
        {
            spuCompany.Delete();
        }

        var addedSpuCompanies = new List<SpuCompany>();
        if (companyIds is not null && companyIds.Count > 0)
        {
            foreach (long companyId in companyIds.Distinct())
            {
                addedSpuCompanies.Add(new SpuCompany(spuId, companyId));
            }
        }

        return new SpuCompanyGenerateResult(addedSpuCompanies, removedSpuCompanies);
    }
}
