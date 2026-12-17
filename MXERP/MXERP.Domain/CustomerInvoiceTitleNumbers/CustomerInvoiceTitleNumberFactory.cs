using Snow.DependencyInjection;
using Snow.Exceptions;

namespace MXERP.Domain.CustomerInvoiceTitleNumbers;

[ScopedService]
public class CustomerInvoiceTitleNumberFactory
{
    private readonly ICustomerInvoiceTitleNumberRepository _repository;

    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="repository">客户票号仓储</param>
    public CustomerInvoiceTitleNumberFactory(ICustomerInvoiceTitleNumberRepository repository)
    {
        _repository = repository ?? throw new ArgumentNullException(nameof(repository));
    }

    /// <summary>
    /// 创建客户票号
    /// </summary>
    /// <param name="invoiceTitle">发票抬头</param>
    /// <param name="padNumber">补充数字</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>客户票号聚合</returns>
    public async Task<CustomerInvoiceTitleNumber> CreateAsync(string invoiceTitle, int padNumber, CancellationToken cancellationToken = default)
    {
        if (await _repository.IsExistByInvoiceTitleExcludeIdAsync(invoiceTitle, null, cancellationToken))
        {
            throw new UserFriendlyException($"发票抬头{invoiceTitle}已存在!");
        }

        return new CustomerInvoiceTitleNumber(invoiceTitle, padNumber);
    }
}
