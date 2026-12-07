using Microsoft.EntityFrameworkCore;
using MXERP.Domain.SerialNumbers;
using MXERP.Domain.Common.Enums;
using Snow.DependencyInjection;

using Snow.EntityFrameworkCore;

using MXERP.Infrastructure.EFCore;

namespace MXERP.Infrastructure.SerialNumbers;

/// <summary>
/// 流水号仓储实现
/// </summary>
[ScopedService]
public class SerialNumberRepository : EfRepository<MXERPDbContext, SerialNumber>, ISerialNumberRepository
{
    /// <summary>
    /// 构造器
    /// </summary>
        /// <param name="unitOfWorkManager">工作单元管理器</param>
    /// <param name="serviceProvider">服务提供器</param>
    public SerialNumberRepository(Snow.Uow.IUnitOfWorkManager unitOfWorkManager, IServiceProvider serviceProvider)
        : base(unitOfWorkManager, serviceProvider)
    {
    }

    /// <inheritdoc />
    public async Task<SerialNumber?> GetByTypeAsync(string type, CancellationToken cancellationToken = default)
    {
        return await (await GetQueryableAsync()).FirstOrDefaultAsync(x => x.Type == type, cancellationToken);
    }

    /// <inheritdoc />
    public async Task<bool> IsExistByTypeExcludeIdAsync(string type, long? id = null, CancellationToken cancellationToken = default)
    {
        return await (await GetQueryableAsync()).AnyAsync(x => x.Type == type && x.Id != id, cancellationToken);
    }

    /// <inheritdoc />
    public async Task<bool> IsExistByPrefixExcludeIdAsync(string prefix, long? id = null, CancellationToken cancellationToken = default)
    {
        return await (await GetQueryableAsync()).AnyAsync(x => x.Prefix == prefix && x.Id != id, cancellationToken);
    }
}
