using Microsoft.EntityFrameworkCore;
using MXERP.Domain.Works;
using Snow.DependencyInjection;

using Snow.EntityFrameworkCore;

using MXERP.Infrastructure.EFCore;

namespace MXERP.Infrastructure.Works;

/// <summary>
/// 工作仓储实现
/// </summary>
[ScopedService]
public class WorkRepository : EfRepository<MXERPDbContext, Work>, IWorkRepository
{
    /// <summary>
    /// 构造器
    /// </summary>
        /// <param name="unitOfWorkManager">工作单元管理器</param>
    /// <param name="serviceProvider">服务提供器</param>
    public WorkRepository(Snow.Uow.IUnitOfWorkManager unitOfWorkManager, IServiceProvider serviceProvider) : base(unitOfWorkManager, serviceProvider)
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
