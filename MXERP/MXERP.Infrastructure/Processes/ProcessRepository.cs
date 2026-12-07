using Microsoft.EntityFrameworkCore;
using MXERP.Domain.Processes;
using MXERP.Domain.Common.Enums;
using Snow.DependencyInjection;

using Snow.EntityFrameworkCore;

using MXERP.Infrastructure.EFCore;

namespace MXERP.Infrastructure.Processes;

/// <summary>
/// 工序仓储实现
/// </summary>
[ScopedService]
public class ProcessRepository : EfRepository<MXERPDbContext, Process>, IProcessRepository
{
    /// <summary>
    /// 构造器
    /// </summary>
        /// <param name="unitOfWorkManager">工作单元管理器</param>
    /// <param name="serviceProvider">服务提供器</param>
    public ProcessRepository(Snow.Uow.IUnitOfWorkManager unitOfWorkManager, IServiceProvider serviceProvider)
        : base(unitOfWorkManager, serviceProvider)
    {
    }

    /// <inheritdoc />
    public async Task<Process?> GetByTypeAndCodeAsync(string type, string code, CancellationToken cancellationToken = default)
    {
        return await (await GetQueryableAsync()).FirstOrDefaultAsync(x => x.Type == type && x.Code == code, cancellationToken);
    }

    /// <inheritdoc />
    public async Task<bool> IsExistByTypeAndCodeExcludeIdAsync(string type, string code, long? id = null, CancellationToken cancellationToken = default)
    {
        return await (await GetQueryableAsync()).AnyAsync(x => x.Type == type && x.Code == code && x.Id != id, cancellationToken);
    }
}
