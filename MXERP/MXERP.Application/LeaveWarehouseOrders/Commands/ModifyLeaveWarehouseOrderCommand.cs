using MXERP.Application.Abstractions.Locking;
using MXERP.Common.Consts;
using MXERP.Domain.LeaveWarehouseOrders;
using Snow.DependencyInjection;
using Snow.Exceptions;
using Snow.Messaging;

namespace MXERP.Application.LeaveWarehouseOrders.Commands;

/// <summary>
/// 修改出仓单命令
/// </summary>
public sealed class ModifyLeaveWarehouseOrderCommand : AddLeaveWarehouseOrderCommand
{
    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="id">出仓单Id</param>
    /// <param name="productType">产品类型</param>
    /// <param name="type">类型</param>
    /// <param name="customerGroupId">客户组Id</param>
    /// <param name="sendCompanyId">发货公司Id</param>
    /// <param name="sender">发货人</param>
    /// <param name="senderTelephone">发货人电话(可空)</param>
    /// <param name="sendArea">发货地区(可空)</param>
    /// <param name="sendAddress">发货地址(可空)</param>
    /// <param name="deliveryCompanyId">收货公司Id</param>
    /// <param name="deliveryer">收货人</param>
    /// <param name="deliveryerTelephone">收货人电话(可空)</param>
    /// <param name="deliveryArea">收货地区(可空)</param>
    /// <param name="deliveryAddress">收货地址(可空)</param>
    /// <param name="leaveWarehouseOrderItems">出仓单项列表</param>
    public ModifyLeaveWarehouseOrderCommand(
        long id,
        string productType,
        string type,
        long customerGroupId,
        long sendCompanyId,
        string sender,
        string? senderTelephone,
        string? sendArea,
        string? sendAddress,
        long deliveryCompanyId,
        string deliveryer,
        string? deliveryerTelephone,
        string? deliveryArea,
        string? deliveryAddress,
        List<LeaveWarehouseOrderItemPayload>? leaveWarehouseOrderItems
    )
        : base(
            productType,
            type,
            customerGroupId,
            sendCompanyId,
            sender,
            senderTelephone,
            sendArea,
            sendAddress,
            deliveryCompanyId,
            deliveryer,
            deliveryerTelephone,
            deliveryArea,
            deliveryAddress,
            leaveWarehouseOrderItems
        )
    {
        Id = id;
    }

    /// <summary>
    /// 出仓单Id
    /// </summary>
    public long Id { get; private set; }
}

/// <summary>
/// 修改出仓单命令处理器
/// </summary>
[TransientService]
public sealed class ModifyLeaveWarehouseOrderCommandHandler
    : ICommandHandler<ModifyLeaveWarehouseOrderCommand, long>
{
    private readonly LeaveWarehouseOrderDomainService _domainService;
    private readonly ILeaveWarehouseOrderRepository _repository;

    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="domainService">出仓单领域服务</param>
    /// <param name="repository">出仓单仓储</param>
    public ModifyLeaveWarehouseOrderCommandHandler(
        LeaveWarehouseOrderDomainService domainService,
        ILeaveWarehouseOrderRepository repository
    )
    {
        _domainService = domainService;
        _repository = repository;
    }

    /// <summary>
    /// 处理修改出仓单命令
    /// </summary>
    /// <param name="command">命令</param>
    /// <param name="cancellationToken">取消令牌</param>
    [DistributedLock(EntityConst.LeaveWarehouseOrder, "command.Id")]
    public async Task<long> HandleAsync(
        ModifyLeaveWarehouseOrderCommand command,
        CancellationToken cancellationToken = default
    )
    {
        LeaveWarehouseOrder model = await _repository.FindAsync(command.Id, cancellationToken)
            ?? throw new UserFriendlyException($"出仓单:{command.Id}不存在!");

        model.Modify(
            command.SendCompanyId,
            command.Sender,
            command.SenderTelephone,
            command.SendArea,
            command.SendAddress,
            command.DeliveryCompanyId,
            command.Deliveryer,
            command.DeliveryerTelephone,
            command.DeliveryArea,
            command.DeliveryAddress
        );

        List<LeaveWarehouseOrderItemData> items = command
            .LeaveWarehouseOrderItems.Select(x => new LeaveWarehouseOrderItemData(
                x.LeaveStockBatchId,
                x.SalesSpuId,
                x.SpuId,
                x.WarehouseId,
                x.Qty,
                x.Remark
            ))
            .ToList();
        await _domainService.SyncLeaveWarehouseOrderItemsAsync(model, items, cancellationToken);
        await _repository.UpdateAsync(model, autoSave: true, cancellationToken);
        return model.Id;
    }
}
