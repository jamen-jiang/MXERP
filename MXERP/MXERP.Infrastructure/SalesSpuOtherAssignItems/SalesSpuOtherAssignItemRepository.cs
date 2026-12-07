using Microsoft.EntityFrameworkCore;
using MXERP.Domain.SalesSpuOtherAssignItems;
using Snow.DependencyInjection;

using Snow.EntityFrameworkCore;

using MXERP.Infrastructure.EFCore;

namespace MXERP.Infrastructure.SalesSpuOtherAssignItems;

/// <summary>
/// 销售产品其他分配项仓储实现
/// </summary>
[ScopedService]
public class SalesSpuOtherAssignItemRepository : EfRepository<MXERPDbContext, SalesSpuOtherAssignItem>, ISalesSpuOtherAssignItemRepository
{
    /// <summary>
    /// 构造器
    /// </summary>
        /// <param name="unitOfWorkManager">工作单元管理器</param>
    /// <param name="serviceProvider">服务提供器</param>
    public SalesSpuOtherAssignItemRepository(Snow.Uow.IUnitOfWorkManager unitOfWorkManager, IServiceProvider serviceProvider)
        : base(unitOfWorkManager, serviceProvider)
    {
    }

    /// <inheritdoc />
    public async Task<SalesSpuOtherAssignItem?> GetBySalesSpuIdAndCoatingAsync(long salesSpuId, string coating, CancellationToken cancellationToken = default)
    {
        return await (await GetQueryableAsync())
            .FirstOrDefaultAsync(x => x.SalesSpuId == salesSpuId && x.Coating == coating, cancellationToken);
    }

    /// <inheritdoc />
    public async Task<bool> IsExistBySalesSpuIdAndCoatingExcludeIdAsync(long salesSpuId, string coating, long? id = null, CancellationToken cancellationToken = default)
    {
        return await (await GetQueryableAsync())
            .AnyAsync(x => x.SalesSpuId == salesSpuId && x.Coating == coating && x.Id != id, cancellationToken);
    }
}
