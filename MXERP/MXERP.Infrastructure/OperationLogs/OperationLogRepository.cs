using Microsoft.EntityFrameworkCore;
using MXERP.Domain.OperationLogs;
using Snow.DependencyInjection;

using Snow.EntityFrameworkCore;

using MXERP.Infrastructure.EFCore;

namespace MXERP.Infrastructure.OperationLogs;

/// <summary>
/// OperationLog仓储实现(对应 Java 仓储), 复用框架 EfRepository
/// </summary>
[ScopedService]
public class OperationLogRepository : EfRepository<MXERPDbContext, OperationLog>, IOperationLogRepository
{
    /// <summary>
    /// 构造器
    /// </summary>
        /// <param name="unitOfWorkManager">工作单元管理器</param>
    /// <param name="serviceProvider">服务提供器</param>
    public OperationLogRepository(Snow.Uow.IUnitOfWorkManager unitOfWorkManager, IServiceProvider serviceProvider)
        : base(unitOfWorkManager, serviceProvider)
    {
    }
}
