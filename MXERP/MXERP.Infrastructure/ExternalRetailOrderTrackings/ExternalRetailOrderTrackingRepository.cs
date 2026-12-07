using Microsoft.EntityFrameworkCore;
using MXERP.Domain.ExternalRetailOrderTrackings;
using Snow.DependencyInjection;

using Snow.EntityFrameworkCore;

using MXERP.Infrastructure.EFCore;

namespace MXERP.Infrastructure.ExternalRetailOrderTrackings;

/// <summary>
/// 外部散镜订单跟踪仓储
/// </summary>
[ScopedService]
public class ExternalRetailOrderTrackingRepository : EfRepository<MXERPDbContext, ExternalRetailOrderTracking>, IExternalRetailOrderTrackingRepository
{
    /// <summary>
    /// 构造器
    /// </summary>
        /// <param name="unitOfWorkManager">工作单元管理器</param>
    /// <param name="serviceProvider">服务提供器</param>
    public ExternalRetailOrderTrackingRepository(Snow.Uow.IUnitOfWorkManager unitOfWorkManager, IServiceProvider serviceProvider)
        : base(unitOfWorkManager, serviceProvider)
    {
    }

    /// <inheritdoc />
    public async Task<ExternalRetailOrderTracking?> GetByNumberAndWorkStepIdAsync(string number, long workStepId, CancellationToken cancellationToken = default)
    {
        return await (await GetQueryableAsync()).FirstOrDefaultAsync(x => x.ExternalRetailOrderNumber == number && x.WorkStepId == workStepId, cancellationToken);
    }

    /// <inheritdoc />
    public async Task<List<ExternalRetailOrderTracking>> GetListByNumberAsync(string number, CancellationToken cancellationToken = default)
    {
        return await (await GetQueryableAsync()).Where(x => x.ExternalRetailOrderNumber == number).ToListAsync(cancellationToken);
    }
}
