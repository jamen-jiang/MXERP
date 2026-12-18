using Microsoft.EntityFrameworkCore;
using MXERP.Domain.SalesSkus;
using Snow.DependencyInjection;

using Snow.EntityFrameworkCore;

using MXERP.Infrastructure.EFCore;

namespace MXERP.Infrastructure.SalesSkus;

/// <summary>
/// 销售SKU仓储实现
/// </summary>
[ScopedService]
public class SalesSkuRepository : EfRepository<MXERPDbContext, SalesSku>, ISalesSkuRepository
{
    /// <summary>
    /// 构造器
    /// </summary>
        /// <param name="unitOfWorkManager">工作单元管理器</param>
    /// <param name="serviceProvider">服务提供器</param>
    public SalesSkuRepository(Snow.Uow.IUnitOfWorkManager unitOfWorkManager, IServiceProvider serviceProvider)
        : base(unitOfWorkManager, serviceProvider)
    {
    }

    /// <inheritdoc />
    public async Task<SalesSku?> GetByAttributesSignatureAsync(string attributesSignature, CancellationToken cancellationToken = default)
    {
        return await (await GetQueryableAsync())
            .FirstOrDefaultAsync(x => x.AttributesSignature == attributesSignature, cancellationToken);
    }

    /// <inheritdoc />
    public async Task<List<SalesSku>> GetBySalesSpuIdAsync(long salesSpuId, CancellationToken cancellationToken = default)
    {
        return await (await GetQueryableAsync())
            .Where(x => x.SalesSpuId == salesSpuId)
            .ToListAsync(cancellationToken);
    }

    /// <inheritdoc />
    public async Task<bool> IsExistByAttributesSignatureAsync(string attributesSignature, CancellationToken cancellationToken = default)
    {
        return await (await GetQueryableAsync())
            .AnyAsync(x => x.AttributesSignature == attributesSignature, cancellationToken);
    }

    /// <inheritdoc />
    public async Task<bool> IsExistByCustomerGroupIdAndOpcExcludeIdAsync(long customerGroupId, string opc, long? id = null, CancellationToken cancellationToken = default)
    {
        return await (await GetQueryableAsync())
            .AnyAsync(x => x.CustomerGroupId == customerGroupId && x.Opc == opc && x.Id != id, cancellationToken);
    }
}
