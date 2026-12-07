using Microsoft.EntityFrameworkCore;
using MXERP.Domain.SpuCompanies;
using Snow.DependencyInjection;

using Snow.EntityFrameworkCore;

using MXERP.Infrastructure.EFCore;

namespace MXERP.Infrastructure.Spus;

/// <summary>
/// 产品公司关联仓储实现
/// </summary>
[ScopedService]
public class SpuCompanyRepository : EfRepository<MXERPDbContext, SpuCompany>, ISpuCompanyRepository
{
    /// <summary>
    /// 构造器
    /// </summary>
        /// <param name="unitOfWorkManager">工作单元管理器</param>
    /// <param name="serviceProvider">服务提供器</param>
    public SpuCompanyRepository(Snow.Uow.IUnitOfWorkManager unitOfWorkManager, IServiceProvider serviceProvider)
        : base(unitOfWorkManager, serviceProvider)
    {
    }

    /// <inheritdoc />
    public async Task<List<SpuCompany>> GetBySpuIdAsync(long spuId, CancellationToken cancellationToken = default)
    {
        return await (await GetQueryableAsync()).Where(x => x.SpuId == spuId).ToListAsync(cancellationToken);
    }

    /// <inheritdoc />
    public async Task<List<SpuCompany>> GetByCompanyIdAsync(long companyId, CancellationToken cancellationToken = default)
    {
        return await (await GetQueryableAsync()).Where(x => x.CompanyId == companyId).ToListAsync(cancellationToken);
    }
}
