using Microsoft.EntityFrameworkCore;
using MXERP.Domain.Dictionaries;
using Snow.DependencyInjection;
using Snow.Domain.Repositories.EntityFrameworkCore;
using Snow.EntityFrameworkCore;

using MXERP.Infrastructure.EFCore;

namespace MXERP.Infrastructure.Dictionaries;

/// <summary>
/// 字典仓储实现
/// </summary>
[Dependency(ServiceLifetime.Scoped)]
public class DictionaryRepository : EfCoreRepository<MXERPDbContext, Dictionary>, IDictionaryRepository
{
    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="dbContextProvider">上下文提供器</param>
    public DictionaryRepository(IDbContextProvider<MXERPDbContext> dbContextProvider)
        : base(dbContextProvider)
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
