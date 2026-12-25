using Microsoft.EntityFrameworkCore;
using MXERP.Domain.SpecAttributes;
using SpecAttributeEntity = MXERP.Domain.SpecAttributes.SpecAttribute;
using MXERP.Domain.Common.Enums;
using Snow.DependencyInjection;

using Snow.EntityFrameworkCore;

using MXERP.Infrastructure.EFCore;

namespace MXERP.Infrastructure.SpecAttributes;

/// <summary>
/// 属性仓储实现
/// </summary>
[ScopedService]
public class SpecAttributeRepository : EfRepository<MXERPDbContext, SpecAttributeEntity>, ISpecAttributeRepository
{
    /// <summary>
    /// 构造器
    /// </summary>
        /// <param name="unitOfWorkManager">工作单元管理器</param>
    /// <param name="serviceProvider">服务提供器</param>
    public SpecAttributeRepository(Snow.Uow.IUnitOfWorkManager unitOfWorkManager, IServiceProvider serviceProvider)
        : base(unitOfWorkManager, serviceProvider)
    {
    }

    /// <inheritdoc />
    public async Task<SpecAttributeEntity?> GetByProductTypeAndCodeAsync(string productType, string code, CancellationToken cancellationToken = default)
    {
        return await (await GetQueryableAsync())
            .FirstOrDefaultAsync(x => x.ProductType == productType && x.Code == code, cancellationToken);
    }

    /// <inheritdoc />
    public async Task<List<SpecAttributeEntity>> GetListByProductTypeAsync(string productType, CancellationToken cancellationToken = default)
    {
        return await (await GetQueryableAsync())
            .Where(x => x.ProductType == productType)
            .ToListAsync(cancellationToken);
    }

    /// <inheritdoc />
    public async Task<bool> IsExistByProductTypeAndCodeExcludeIdAsync(string productType, string code, long? id = null, CancellationToken cancellationToken = default)
    {
        return await (await GetQueryableAsync())
            .AnyAsync(x => x.ProductType == productType && x.Code == code && x.Id != id, cancellationToken);
    }

    /// <inheritdoc />
    public async Task<SpecAttributeEntity?> GetWithItemsAsync(long id, CancellationToken cancellationToken = default)
    {
        return await (await GetQueryableAsync())
            .Include(x => x.SpecAttributeItems)
            .Include(x => x.SpecAttributeValidateRules)
            .FirstOrDefaultAsync(x => x.Id == id, cancellationToken);
    }
}
