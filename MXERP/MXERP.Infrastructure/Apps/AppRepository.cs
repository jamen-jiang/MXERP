using Microsoft.EntityFrameworkCore;
using MXERP.Domain.Apps;
using Snow.DependencyInjection;

using Snow.EntityFrameworkCore;

using MXERP.Infrastructure.EFCore;

namespace MXERP.Infrastructure.Apps;

/// <summary>
/// 应用仓储实现(对应 Java 的 AppRepository), 复用框架 EfRepository
/// </summary>
[ScopedService]
public class AppRepository : EfRepository<MXERPDbContext, App>, IAppRepository
{
    /// <summary>
    /// 构造器
    /// </summary>
        /// <param name="unitOfWorkManager">工作单元管理器</param>
    /// <param name="serviceProvider">服务提供器</param>
    public AppRepository(Snow.Uow.IUnitOfWorkManager unitOfWorkManager, IServiceProvider serviceProvider)
        : base(unitOfWorkManager, serviceProvider)
    {
    }

    /// <inheritdoc />
    public async Task<List<App>> GetWithChildrenAsync(long id, CancellationToken cancellationToken = default)
    {
        string idStr = id.ToString();
        return await (await GetQueryableAsync())
            .Where(x => x.Id == id
                || x.Level == idStr
                || x.Level!.StartsWith(idStr + ",")
                || x.Level!.EndsWith("," + idStr)
                || x.Level!.Contains("," + idStr + ","))
            .ToListAsync(cancellationToken);
    }

    /// <inheritdoc />
    public async Task<List<App>> GetByParentIdAsync(long parentId, CancellationToken cancellationToken = default)
    {
        return await (await GetQueryableAsync())
            .Where(x => x.ParentId == parentId)
            .ToListAsync(cancellationToken);
    }
}
