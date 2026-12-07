using Microsoft.EntityFrameworkCore;
using MXERP.Domain.Dictionaries;
using Snow.DependencyInjection;

using Snow.EntityFrameworkCore;

using MXERP.Infrastructure.EFCore;

namespace MXERP.Infrastructure.Dictionaries;

/// <summary>
/// 字典仓储实现
/// </summary>
[ScopedService]
public class DictionaryRepository : EfRepository<MXERPDbContext, Dictionary>, IDictionaryRepository
{
    /// <summary>
    /// 构造器
    /// </summary>
        /// <param name="unitOfWorkManager">工作单元管理器</param>
    /// <param name="serviceProvider">服务提供器</param>
    public DictionaryRepository(Snow.Uow.IUnitOfWorkManager unitOfWorkManager, IServiceProvider serviceProvider)
        : base(unitOfWorkManager, serviceProvider)
    {
    }

    /// <inheritdoc />
    public async Task<bool> IsExistByCategoryExcludeIdAsync(string category, long? id = null, CancellationToken cancellationToken = default)
    {
        return await (await GetQueryableAsync()).AnyAsync(x => x.Category == category && x.Id != id, cancellationToken);
    }

    /// <inheritdoc />
    public async Task<bool> IsExistByNameExcludeIdAsync(string name, long? id = null, CancellationToken cancellationToken = default)
    {
        return await (await GetQueryableAsync()).AnyAsync(x => x.Name == name && x.Id != id, cancellationToken);
    }

    /// <inheritdoc />
    public async Task<Dictionary?> GetWithItemsAsync(long id, CancellationToken cancellationToken = default)
    {
        // 软删除由 SnowDbContext 的全局查询过滤器处理, 这里不必再过滤 IsDeleted
        return await (await GetQueryableAsync())
            .Include(x => x.DictionaryItems)
            .FirstOrDefaultAsync(x => x.Id == id, cancellationToken);
    }
}
