using Microsoft.EntityFrameworkCore;
using MXERP.Domain.CustomerInvoiceTitleNumbers;
using Snow.DependencyInjection;

using Snow.EntityFrameworkCore;

using MXERP.Infrastructure.EFCore;

namespace MXERP.Infrastructure.CustomerInvoiceTitleNumbers;

/// <summary>
/// 客户票号仓储实现
/// </summary>
[ScopedService]
public class CustomerInvoiceTitleNumberRepository : EfRepository<MXERPDbContext, CustomerInvoiceTitleNumber>, ICustomerInvoiceTitleNumberRepository
{
    /// <summary>
    /// 构造器
    /// </summary>
        /// <param name="unitOfWorkManager">工作单元管理器</param>
    /// <param name="serviceProvider">服务提供器</param>
    public CustomerInvoiceTitleNumberRepository(Snow.Uow.IUnitOfWorkManager unitOfWorkManager, IServiceProvider serviceProvider)
        : base(unitOfWorkManager, serviceProvider)
    {
    }

    /// <inheritdoc />
    public async Task<CustomerInvoiceTitleNumber?> GetByInvoiceTitleAsync(string invoiceTitle, CancellationToken cancellationToken = default)
    {
        return await (await GetQueryableAsync()).FirstOrDefaultAsync(x => x.InvoiceTitle == invoiceTitle, cancellationToken);
    }

    /// <inheritdoc />
    public async Task<bool> IsExistByInvoiceTitleExcludeIdAsync(string invoiceTitle, long? id = null, CancellationToken cancellationToken = default)
    {
        return await (await GetQueryableAsync()).AnyAsync(x => x.InvoiceTitle == invoiceTitle && x.Id != id, cancellationToken);
    }
}
