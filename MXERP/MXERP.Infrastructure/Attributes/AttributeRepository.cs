using Microsoft.EntityFrameworkCore;
using MXERP.Domain.Attributes;
using AttributeEntity = MXERP.Domain.Attributes.Attribute;
using MXERP.Domain.Common.Enums;
using Snow.DependencyInjection;

using Snow.EntityFrameworkCore;

using MXERP.Infrastructure.EFCore;

namespace MXERP.Infrastructure.Attributes;

/// <summary>
/// 属性仓储实现
/// </summary>
[ScopedService]
public class AttributeRepository : EfRepository<MXERPDbContext, AttributeEntity>, IAttributeRepository
{
    /// <summary>
    /// 构造器
    /// </summary>
        /// <param name="unitOfWorkManager">工作单元管理器</param>
    /// <param name="serviceProvider">服务提供器</param>
    public AttributeRepository(Snow.Uow.IUnitOfWorkManager unitOfWorkManager, IServiceProvider serviceProvider)
        : base(unitOfWorkManager, serviceProvider)
    {
    }

    /// <inheritdoc />
    public async Task<AttributeEntity?> GetByProductTypeAndScopeAndCodeAsync(string productType, string scope, string code, CancellationToken cancellationToken = default)
    {
        return await (await GetQueryableAsync())
            .FirstOrDefaultAsync(x => x.ProductType == productType && x.Scope == scope && x.Code == code, cancellationToken);
    }

    /// <inheritdoc />
    public async Task<List<AttributeEntity>> GetListByProductTypeAndScopeAsync(string productType, string scope, CancellationToken cancellationToken = default)
    {
        return await (await GetQueryableAsync())
            .Where(x => x.ProductType == productType && x.Scope == scope)
            .ToListAsync(cancellationToken);
    }

    /// <inheritdoc />
    public async Task<bool> IsExistByProductTypeAndScopeAndCodeExcludeIdAsync(string productType, string scope, string code, long? id = null, CancellationToken cancellationToken = default)
    {
        return await (await GetQueryableAsync())
            .AnyAsync(x => x.ProductType == productType && x.Scope == scope && x.Code == code && x.Id != id, cancellationToken);
    }

    /// <inheritdoc />
    public async Task<AttributeEntity?> GetWithItemsAsync(long id, CancellationToken cancellationToken = default)
    {
        return await (await GetQueryableAsync())
            .Include(x => x.AttributeItems)
            .Include(x => x.AttributeValidateRules)
            .FirstOrDefaultAsync(x => x.Id == id, cancellationToken);
    }
}
