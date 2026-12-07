using Microsoft.EntityFrameworkCore;
using MXERP.Domain.Suppliers;
using Snow.DependencyInjection;

using Snow.EntityFrameworkCore;

using MXERP.Infrastructure.EFCore;

namespace MXERP.Infrastructure.Suppliers;

/// <summary>
/// 供应商仓储实现(对应 Java SupplierRepository), 复用框架 EfRepository
/// </summary>
[ScopedService]
public class SupplierRepository : EfRepository<MXERPDbContext, Supplier>, ISupplierRepository
{
    /// <summary>
    /// 构造器
    /// </summary>
        /// <param name="unitOfWorkManager">工作单元管理器</param>
    /// <param name="serviceProvider">服务提供器</param>
    public SupplierRepository(Snow.Uow.IUnitOfWorkManager unitOfWorkManager, IServiceProvider serviceProvider)
        : base(unitOfWorkManager, serviceProvider)
    {
    }

    /// <inheritdoc />
    public async Task<Supplier?> GetByCodeAsync(string code, CancellationToken cancellationToken = default)
    {
        return await (await GetQueryableAsync()).FirstOrDefaultAsync(x => x.Code == code, cancellationToken);
    }

    /// <inheritdoc />
    public async Task<bool> IsExistByCodeExcludeIdAsync(string code, long? id = null, CancellationToken cancellationToken = default)
    {
        return await (await GetQueryableAsync()).AnyAsync(x => x.Code == code && x.Id != id, cancellationToken);
    }
}
