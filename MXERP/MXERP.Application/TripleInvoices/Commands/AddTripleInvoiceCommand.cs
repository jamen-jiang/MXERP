using MXERP.Domain.TripleInvoices;
using Snow.DependencyInjection;
using Snow.Messaging;

namespace MXERP.Application.TripleInvoices.Commands;

/// <summary>
/// 新增三联发票命令
/// </summary>
/// <remarks>
/// 对应 Java 侧 AddTripleInvoiceCommand。
/// </remarks>
public sealed class AddTripleInvoiceCommand : ICommand
{
    /// <summary>
    /// 构造器(供反序列化使用)
    /// </summary>
    public AddTripleInvoiceCommand()
    {
    }

    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="retailOrderId">零售单Id</param>
    public AddTripleInvoiceCommand(long retailOrderId)
    {
        RetailOrderId = retailOrderId;
    }

    /// <summary>
    /// 零售单Id
    /// </summary>
    public long RetailOrderId { get; private set; }
}

/// <summary>
/// 新增三联发票命令处理器
/// </summary>
/// <remarks>
/// 领域服务内部会发布 TripleInvoiceAddedEvent, 发票编号由 CustomerInvoiceTitleNumberEventHandler 递增维护。
/// </remarks>
[TransientService]
public sealed class AddTripleInvoiceCommandHandler : ICommandHandler<AddTripleInvoiceCommand>
{
    private readonly TripleInvoiceDomainService _tripleInvoiceDomainService;
    private readonly ITripleInvoiceRepository _tripleInvoiceRepository;
    private readonly Config.MXERPOptions _options;

    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="tripleInvoiceDomainService">三联发票领域服务</param>
    /// <param name="tripleInvoiceRepository">三联发票仓储</param>
    /// <param name="options">系统配置</param>
    public AddTripleInvoiceCommandHandler(
        TripleInvoiceDomainService tripleInvoiceDomainService,
        ITripleInvoiceRepository tripleInvoiceRepository,
        Microsoft.Extensions.Options.IOptions<Config.MXERPOptions> options)
    {
        _tripleInvoiceDomainService = tripleInvoiceDomainService;
        _tripleInvoiceRepository = tripleInvoiceRepository;
        _options = options.Value;
    }

    /// <summary>
    /// 处理
    /// </summary>
    /// <param name="command">命令</param>
    /// <param name="cancellationToken">取消令牌</param>
    public async Task HandleAsync(AddTripleInvoiceCommand command, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(command);

        TripleInvoice? model = await _tripleInvoiceDomainService.CreateAsync(command.RetailOrderId, _options.CustomerInvoiceTitlePadNumber, cancellationToken);
        if (model is null)
        {
            return;
        }

        await _tripleInvoiceRepository.InsertAsync(model, autoSave: true, cancellationToken);
    }
}
