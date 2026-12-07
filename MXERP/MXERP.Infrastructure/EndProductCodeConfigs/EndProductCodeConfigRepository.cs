using Microsoft.EntityFrameworkCore;
using MXERP.Domain.EndProductCodeConfigs;
using MXERP.Domain.Common.Enums;
using Snow.DependencyInjection;

using Snow.EntityFrameworkCore;

using MXERP.Infrastructure.EFCore;

namespace MXERP.Infrastructure.EndProductCodeConfigs;

/// <summary>
/// 成品代码配置仓储实现
/// </summary>
[ScopedService]
public class EndProductCodeConfigRepository : EfRepository<MXERPDbContext, EndProductCodeConfig>, IEndProductCodeConfigRepository
{
    /// <summary>
    /// 构造器
    /// </summary>
        /// <param name="unitOfWorkManager">工作单元管理器</param>
    /// <param name="serviceProvider">服务提供器</param>
    public EndProductCodeConfigRepository(Snow.Uow.IUnitOfWorkManager unitOfWorkManager, IServiceProvider serviceProvider)
        : base(unitOfWorkManager, serviceProvider)
    {
    }

    /// <inheritdoc />
    public async Task<EndProductCodeConfig?> GetBySpuIdAndDegreesTypeAsync(long spuId, string degreesType, CancellationToken cancellationToken = default)
    {
        return await (await GetQueryableAsync()).FirstOrDefaultAsync(x => x.SpuId == spuId && x.DegreesType == degreesType, cancellationToken);
    }

    /// <inheritdoc />
    public async Task<bool> IsExistBySpuIdAndDegreesTypeExcludeIdAsync(long spuId, string degreesType, long? id = null, CancellationToken cancellationToken = default)
    {
        return await (await GetQueryableAsync()).AnyAsync(x => x.SpuId == spuId && x.DegreesType == degreesType && x.Id != id, cancellationToken);
    }
}
