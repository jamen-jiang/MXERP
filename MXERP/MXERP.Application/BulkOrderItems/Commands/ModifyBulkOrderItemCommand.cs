using MXERP.Application.BulkOrders.Commands;
using MXERP.Application.Abstractions.Locking;
using MXERP.Common.Consts;
using MXERP.Domain.BulkOrderItems;
using MXERP.Domain.CustomersSpus;
using Snow.DependencyInjection;
using Snow.Exceptions;
using Snow.Messaging;

namespace MXERP.Application.BulkOrderItems.Commands;

/// <summary>
/// 修改批量订单项命令(对应 Java ModifyBulkOrderItemCommand)
/// </summary>
public sealed class ModifyBulkOrderItemCommand : ICommand<long>
{
    /// <summary>
    /// 构造器
    /// </summary>
    public ModifyBulkOrderItemCommand()
    {
    }

    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="id">批量订单项Id</param>
    /// <param name="customerSpuId">客人产品Id(可空)</param>
    /// <param name="packetInfo">包装信息(可空)</param>
    /// <param name="remark">备注(可空)</param>
    /// <param name="salesSkus">销售Sku行(可空)</param>
    /// <param name="attachmentIds">附件Id集合(可空)</param>
    public ModifyBulkOrderItemCommand(long id, long? customerSpuId, string? packetInfo, string? remark, List<BulkOrderItemSalesSkuPayload>? salesSkus, List<long>? attachmentIds)
    {
        Id = id;
        CustomerSpuId = customerSpuId;
        PacketInfo = packetInfo;
        Remark = remark;
        SalesSkus = salesSkus ?? [];
        AttachmentIds = attachmentIds;
    }

    /// <summary>
    /// 批量订单项Id
    /// </summary>
    public long Id { get; set; }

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
/// 修改批量订单项命令处理器
/// </summary>
[TransientService]
public sealed class ModifyBulkOrderItemCommandHandler : ICommandHandler<ModifyBulkOrderItemCommand, long>
{
    private readonly IBulkOrderItemDomainService _bulkOrderItemDomainService;
    private readonly IBulkOrderItemRepository _bulkOrderItemRepository;
    private readonly ICustomerSpuRepository _customerSpuRepository;

    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="bulkOrderItemDomainService">批量订单项领域服务</param>
    /// <param name="bulkOrderItemRepository">批量订单项仓储</param>
    /// <param name="customerSpuRepository">客人产品仓储</param>
    public ModifyBulkOrderItemCommandHandler(IBulkOrderItemDomainService bulkOrderItemDomainService, IBulkOrderItemRepository bulkOrderItemRepository, ICustomerSpuRepository customerSpuRepository)
    {
        _bulkOrderItemDomainService = bulkOrderItemDomainService;
        _bulkOrderItemRepository = bulkOrderItemRepository;
        _customerSpuRepository = customerSpuRepository;
    }

    /// <inheritdoc />
    [DistributedLock(EntityConst.BulkOrderItem, "command.Id")]
    public async Task<long> HandleAsync(ModifyBulkOrderItemCommand command, CancellationToken cancellationToken)
    {
        string? customerSpuCode = null;
        if (command.CustomerSpuId != null)
        {
            CustomerSpu customerSpu = await _customerSpuRepository.FindAsync(command.CustomerSpuId.Value, cancellationToken)
                ?? throw new UserFriendlyException($"客人产品{command.CustomerSpuId}不存在!");
            customerSpuCode = customerSpu.Code;
        }

        BulkOrderItem model = await _bulkOrderItemDomainService.ModifyAsync(
            command.Id,
            command.CustomerSpuId,
            customerSpuCode,
            command.PacketInfo,
            command.Remark,
            command.AttachmentIds,
            null,
            cancellationToken);

        await _bulkOrderItemDomainService.SyncSalesSkusAsync(model, command.SalesSkus.Select(x => x.ToData()).ToList(), cancellationToken);
        await _bulkOrderItemRepository.UpdateAsync(model, autoSave: true, cancellationToken);

        return model.Id;
    }
}
