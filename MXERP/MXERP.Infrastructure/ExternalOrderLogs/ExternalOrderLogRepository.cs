using MXERP.Domain.ExternalOrderLogs;
using Snow.DependencyInjection;

using Snow.EntityFrameworkCore;

using MXERP.Infrastructure.EFCore;

namespace MXERP.Infrastructure.ExternalOrderLogs;

/// <summary>
/// 外部订单日志仓储
/// </summary>
[ScopedService]
public class ExternalOrderLogRepository : EfRepository<MXERPDbContext, ExternalOrderLog>, IExternalOrderLogRepository
{
    /// <summary>
    /// 构造器
    /// </summary>
        /// <param name="unitOfWorkManager">工作单元管理器</param>
    /// <param name="serviceProvider">服务提供器</param>
    public ExternalOrderLogRepository(Snow.Uow.IUnitOfWorkManager unitOfWorkManager, IServiceProvider serviceProvider)
        : base(unitOfWorkManager, serviceProvider)
    {
    }
}
