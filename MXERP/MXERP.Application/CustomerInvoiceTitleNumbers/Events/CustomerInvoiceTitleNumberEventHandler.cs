using MXERP.Application.Config;
using MXERP.Common.Exceptions;
using MXERP.Domain.CustomerInvoiceTitleNumbers;
using MXERP.Domain.Stores;
using MXERP.Domain.TripleInvoices;
using Microsoft.Extensions.Options;
using Snow.EventBus;

namespace MXERP.Application.CustomerInvoiceTitleNumbers.Events;

/// <summary>
/// 客户票号事件处理器: 三联发票生成后把该门店发票抬头的票号自增一位
/// </summary>
/// <remarks>
/// 对应 Java 侧 CustomerInvoiceTitleNumberEventHandler.on(TripleInvoiceAddedEvent)。
/// 票号不存在时按配置的补充数字新建一条, 然后再自增(与 Java 一致, 新建也走 increment)。
/// </remarks>
public sealed class CustomerInvoiceTitleNumberEventHandler : IEventHandler<TripleInvoiceAddedEvent>
{
    private readonly IStoreRepository _storeRepository;
    private readonly ICustomerInvoiceTitleNumberRepository _customerInvoiceTitleNumberRepository;
    private readonly ICustomerInvoiceTitleNumberFactory _customerInvoiceTitleNumberFactory;
    private readonly MXERPOptions _options;

    /// <summary>
    /// 构造器
    /// </summary>
    public CustomerInvoiceTitleNumberEventHandler(
        IStoreRepository storeRepository,
        ICustomerInvoiceTitleNumberRepository customerInvoiceTitleNumberRepository,
        ICustomerInvoiceTitleNumberFactory customerInvoiceTitleNumberFactory,
        IOptions<MXERPOptions> options)
    {
        _storeRepository = storeRepository;
        _customerInvoiceTitleNumberRepository = customerInvoiceTitleNumberRepository;
        _customerInvoiceTitleNumberFactory = customerInvoiceTitleNumberFactory;
        _options = options.Value;
    }

    /// <inheritdoc />
    public async Task HandleAsync(TripleInvoiceAddedEvent @event, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(@event);

        Store? store = await _storeRepository.FindAsync(@event.StoreId, includeDetails: false, cancellationToken);
        if (store is null)
        {
            throw new ApiException("门店不存在!");
        }

        if (store.InvoiceTitle.IsNullOrWhiteSpace())
        {
            throw new ApiException("门店发票抬头不能为空!");
        }

        string invoiceTitle = store.InvoiceTitle;
        CustomerInvoiceTitleNumber? number = await _customerInvoiceTitleNumberRepository.GetByInvoiceTitleAsync(invoiceTitle, cancellationToken);
        bool isNew = number is null;
        number ??= await _customerInvoiceTitleNumberFactory.CreateAsync(invoiceTitle, _options.CustomerInvoiceTitlePadNumber, cancellationToken);

        number.Increment();

        if (isNew)
        {
            await _customerInvoiceTitleNumberRepository.InsertAsync(number, autoSave: true, cancellationToken);
        }
        else
        {
            await _customerInvoiceTitleNumberRepository.UpdateAsync(number, autoSave: true, cancellationToken);
        }
    }
}
