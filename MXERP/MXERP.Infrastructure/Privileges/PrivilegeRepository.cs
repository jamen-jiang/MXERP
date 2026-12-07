using Microsoft.EntityFrameworkCore;
using MXERP.Domain.Privileges;
using MXERP.Domain.Common.Enums;
using Snow.DependencyInjection;

using Snow.EntityFrameworkCore;

using MXERP.Infrastructure.EFCore;

namespace MXERP.Infrastructure.Privileges;

/// <summary>
/// 权限仓储实现(对应 Java 的 PrivilegeRepository), 复用框架 EfRepository
/// </summary>
[ScopedService]
public class PrivilegeRepository : EfRepository<MXERPDbContext, Privilege>, IPrivilegeRepository
{
    /// <summary>
    /// 构造器
    /// </summary>
        /// <param name="unitOfWorkManager">工作单元管理器</param>
    /// <param name="serviceProvider">服务提供器</param>
    public PrivilegeRepository(Snow.Uow.IUnitOfWorkManager unitOfWorkManager, IServiceProvider serviceProvider)
        : base(unitOfWorkManager, serviceProvider)
    {
    }

    /// <inheritdoc />
    public async Task<List<Privilege>> GetListByMasterAsync(string master, long masterValue, CancellationToken cancellationToken = default)
    {
        return await (await GetQueryableAsync())
            .Where(x => x.Master == master && x.MasterValue == masterValue)
            .ToListAsync(cancellationToken);
    }
}
