using Microsoft.EntityFrameworkCore;
using MXERP.Domain.Works;
using Snow.DependencyInjection;
using Snow.Domain.Repositories.EntityFrameworkCore;
using Snow.EntityFrameworkCore;

using MXERP.Infrastructure.EFCore;

namespace MXERP.Infrastructure.Works;

/// <summary>
/// 工作仓储实现
/// </summary>
[Dependency(ServiceLifetime.Scoped)]
public class WorkRepository : EfCoreRepository<MXERPDbContext, Work>, IWorkRepository
{
    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="dbContextProvider">数据库上下文提供器</param>
    public WorkRepository(IDbContextProvider<MXERPDbContext> dbContextProvider) : base(dbContextProvider)
    {
    }

    /// <inheritdoc />
    public async Task<Work?> GetByWorkflowIdAsync(string workflowId, CancellationToken cancellationToken = default)
    {
        return await (await GetQueryableAsync())
            .Include(x => x.WorkLogs)
            .FirstOrDefaultAsync(x => x.WorkflowId == workflowId, cancellationToken);
    }
}
