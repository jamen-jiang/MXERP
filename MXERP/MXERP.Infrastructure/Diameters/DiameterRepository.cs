using Microsoft.EntityFrameworkCore;
using MXERP.Domain.Diameters;
using Snow.DependencyInjection;

using Snow.EntityFrameworkCore;

using MXERP.Infrastructure.EFCore;

namespace MXERP.Infrastructure.Diameters;

/// <summary>
/// 直径仓储实现(对应 Java DiameterRepository), 复用框架 EfRepository
/// </summary>
[ScopedService]
public class DiameterRepository : EfRepository<MXERPDbContext, Diameter>, IDiameterRepository
{
    /// <summary>
    /// 构造器
    /// </summary>
        /// <param name="unitOfWorkManager">工作单元管理器</param>
    /// <param name="serviceProvider">服务提供器</param>
    public DiameterRepository(Snow.Uow.IUnitOfWorkManager unitOfWorkManager, IServiceProvider serviceProvider)
        : base(unitOfWorkManager, serviceProvider)
    {
    }

    /// <inheritdoc />
    public async Task<Diameter?> GetBySizeAsync(int size, CancellationToken cancellationToken = default)
    {
        return await (await GetQueryableAsync()).FirstOrDefaultAsync(x => x.Size == size, cancellationToken);
    }

    /// <inheritdoc />
    public async Task<Diameter?> GetDefaultAsync(CancellationToken cancellationToken = default)
    {
        return await (await GetQueryableAsync()).FirstOrDefaultAsync(x => x.IsDefault, cancellationToken);
    }

    /// <inheritdoc />
    public async Task<bool> IsExistBySizeExcludeIdAsync(int size, long? id = null, CancellationToken cancellationToken = default)
    {
        return await (await GetQueryableAsync()).AnyAsync(x => x.Size == size && x.Id != id, cancellationToken);
    }

    /// <inheritdoc />
    public async Task<bool> IsExistByColorExcludeIdAsync(string color, long? id = null, CancellationToken cancellationToken = default)
    {
        return await (await GetQueryableAsync()).AnyAsync(x => x.Color == color && x.Id != id, cancellationToken);
    }
}
