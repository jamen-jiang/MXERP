using MXERP.Application.BulkOrders.Commands;
using MXERP.Application.Abstractions.Locking;
using MXERP.Common.Consts;
using MXERP.Domain.BulkOrderItems;
using MXERP.Domain.CustomersSpus;
using MXERP.Domain.SalesSpus;
using Snow.DependencyInjection;
using Snow.Exceptions;
using Snow.Messaging;

namespace MXERP.Application.BulkOrderItems.Commands;

/// <summary>
/// 新增批量订单项命令(对应 Java AddBulkOrderItemCommand)
/// </summary>
public sealed class AddBulkOrderItemCommand : ICommand<long>
{
    /// <summary>
    /// 构造器
    /// </summary>
    public AddBulkOrderItemCommand()
    {
    }

    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="bulkOrderId">批量订单Id</param>
    /// <param name="salesSpuId">销售产品Id</param>
    /// <param name="customerSpuId">客人产品Id(可空)</param>
    /// <param name="packetInfo">包装信息(可空)</param>
    /// <param name="remark">备注(可空)</param>
    /// <param name="salesSkus">销售Sku行(可空)</param>
    /// <param name="attachmentIds">附件Id集合(可空)</param>
    public AddBulkOrderItemCommand(long bulkOrderId, long salesSpuId, long? customerSpuId, string? packetInfo, string? remark, List<BulkOrderItemSalesSkuPayload>? salesSkus, List<long>? attachmentIds)
    {
        BulkOrderId = bulkOrderId;
        SalesSpuId = salesSpuId;
        CustomerSpuId = customerSpuId;
        PacketInfo = packetInfo;
        Remark = remark;
        SalesSkus = salesSkus ?? [];
        AttachmentIds = attachmentIds;
    }

    /// <summary>
    /// 批量订单Id
    /// </summary>
    public long BulkOrderId { get; set; }

    /// <summary>
    /// 销售产品Id
    /// </summary>
    public long SalesSpuId { get; set; }

    /// <summary>
    /// 客人产品Id(可空)
    /// </summary>
    public long? CustomerSpuId { get; set; }

    /// <summary>
    /// 包装信息(可空)
    /// </summary>
    public string? PacketInfo { get; set; }

    /// <summary>
    /// 备注(可空)
    /// </summary>
    public string? Remark { get; set; }

    /// <summary>
    /// 销售Sku行
    /// </summary>
    public List<BulkOrderItemSalesSkuPayload> SalesSkus { get; set; } = [];

    /// <summary>
    /// 附件Id集合(可空)
    /// </summary>
    public List<long>? AttachmentIds { get; set; }
}

/// <summary>
/// 新增批量订单项命令处理器
/// </summary>
[TransientService]
public sealed class AddBulkOrderItemCommandHandler : ICommandHandler<AddBulkOrderItemCommand, long>
{
    private readonly IBulkOrderItemDomainService _bulkOrderItemDomainService;
    private readonly IBulkOrderItemRepository _bulkOrderItemRepository;
    private readonly ISalesSpuRepository _salesSpuRepository;
    private readonly ICustomerSpuRepository _customerSpuRepository;

    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="bulkOrderItemDomainService">批量订单项领域服务</param>
    /// <param name="bulkOrderItemRepository">批量订单项仓储</param>
    /// <param name="salesSpuRepository">销售产品仓储</param>
    /// <param name="customerSpuRepository">客人产品仓储</param>
    public AddBulkOrderItemCommandHandler(IBulkOrderItemDomainService bulkOrderItemDomainService, IBulkOrderItemRepository bulkOrderItemRepository, ISalesSpuRepository salesSpuRepository, ICustomerSpuRepository customerSpuRepository)
    {
        _bulkOrderItemDomainService = bulkOrderItemDomainService;
        _bulkOrderItemRepository = bulkOrderItemRepository;
        _salesSpuRepository = salesSpuRepository;
        _customerSpuRepository = customerSpuRepository;
    }

    /// <inheritdoc />
    public async Task<long> HandleAsync(AddBulkOrderItemCommand command, CancellationToken cancellationToken)
    {
        SalesSpu salesSpu = await _salesSpuRepository.GetWithDetailsAsync(command.SalesSpuId, cancellationToken)
            ?? throw new UserFriendlyException($"销售产品{command.SalesSpuId}不存在!");

        string? customerSpuCode = null;
        if (command.CustomerSpuId != null)
        {
            CustomerSpu customerSpu = await _customerSpuRepository.FindAsync(command.CustomerSpuId.Value, cancellationToken)
                ?? throw new UserFriendlyException($"客人产品{command.CustomerSpuId}不存在!");
            customerSpuCode = customerSpu.Code;
        }

        SalesSpuAssignItem assignItem = salesSpu.GetDefaultAssignItem();

        BulkOrderItem model = await _bulkOrderItemDomainService.CreateAsync(
            command.BulkOrderId,
            salesSpu.Id,
            salesSpu.Code,
            command.CustomerSpuId,
            customerSpuCode,
            assignItem.SpuId,
            assignItem.WarehouseId,
            command.PacketInfo,
            command.Remark,
            command.AttachmentIds,
            null,
            cancellationToken);

        await _bulkOrderItemDomainService.SyncSalesSkusAsync(model, command.SalesSkus.Select(x => x.ToData()).ToList(), cancellationToken);
        await _bulkOrderItemRepository.InsertAsync(model, autoSave: true, cancellationToken);

        return model.Id;
    }
}
