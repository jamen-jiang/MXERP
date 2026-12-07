using Microsoft.EntityFrameworkCore;
using MXERP.Domain.TripleInvoices;
using Snow.DependencyInjection;

using Snow.EntityFrameworkCore;

using MXERP.Infrastructure.EFCore;

namespace MXERP.Infrastructure.TripleInvoices;

/// <summary>
/// 三联发票仓储
/// </summary>
[ScopedService]
public class TripleInvoiceRepository : EfRepository<MXERPDbContext, TripleInvoice>, ITripleInvoiceRepository
{
    /// <summary>
    /// 构造器
    /// </summary>
        /// <param name="unitOfWorkManager">工作单元管理器</param>
    /// <param name="serviceProvider">服务提供器</param>
    public TripleInvoiceRepository(Snow.Uow.IUnitOfWorkManager unitOfWorkManager, IServiceProvider serviceProvider)
        : base(unitOfWorkManager, serviceProvider)
    {
    }

    /// <inheritdoc />
    public async Task<TripleInvoice?> GetByNumberAsync(string number, CancellationToken cancellationToken = default)
    {
        return await (await GetQueryableAsync()).FirstOrDefaultAsync(x => x.Number == number, cancellationToken);
    }

    /// <inheritdoc />
    public async Task<TripleInvoice?> GetMaxByStoreInvoiceTitleAsync(string storeInvoiceTitle, CancellationToken cancellationToken = default)
    {
        return await (await GetQueryableAsync()).Where(x => x.StoreInvoiceTitle == storeInvoiceTitle).OrderByDescending(x => x.Number).FirstOrDefaultAsync(cancellationToken);
    }

    /// <inheritdoc />
    public async Task<bool> IsExistByRetailOrderIdAsync(long retailOrderId, CancellationToken cancellationToken = default)
    {
        return await (await GetQueryableAsync()).AnyAsync(x => x.RetailOrderId == retailOrderId, cancellationToken);
    }
}
