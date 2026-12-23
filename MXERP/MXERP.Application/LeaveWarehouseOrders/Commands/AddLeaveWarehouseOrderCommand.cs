using MXERP.Domain.LeaveWarehouseOrders;
using Snow.DependencyInjection;
using Snow.Exceptions;
using Snow.Messaging;

namespace MXERP.Application.LeaveWarehouseOrders.Commands;

/// <summary>
/// 添加出仓单命令
/// </summary>
public class AddLeaveWarehouseOrderCommand : ICommand<long>
{
    /// <summary>
    /// 构造器
    /// </summary>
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
    public AddLeaveWarehouseOrderCommand(
        string? productType,
        string? type,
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
    {
        ProductType = productType?.Trim();
        Type = type?.Trim();
        CustomerGroupId = customerGroupId;
        SendCompanyId = sendCompanyId;
        Sender = sender;
        SenderTelephone = senderTelephone;
        SendArea = sendArea;
        SendAddress = sendAddress;
        DeliveryCompanyId = deliveryCompanyId;
        Deliveryer = deliveryer;
        DeliveryerTelephone = deliveryerTelephone;
        DeliveryArea = deliveryArea;
        DeliveryAddress = deliveryAddress;
        LeaveWarehouseOrderItems = leaveWarehouseOrderItems ?? [];
    }

    /// <summary>
    /// 产品类型
    /// </summary>
    public string ProductType { get; private set; }

    /// <summary>
    /// 类型
    /// </summary>
    public string Type { get; private set; }

    /// <summary>
    /// 客户组Id
    /// </summary>
    public long CustomerGroupId { get; private set; }

    /// <summary>
    /// 发货公司Id
    /// </summary>
    public long SendCompanyId { get; private set; }

    /// <summary>
    /// 发货人
    /// </summary>
    public string Sender { get; private set; }

    /// <summary>
    /// 发货人电话(可空)
    /// </summary>
    public string? SenderTelephone { get; private set; }

    /// <summary>
    /// 发货地区(可空)
    /// </summary>
    public string? SendArea { get; private set; }

    /// <summary>
    /// 发货地址(可空)
    /// </summary>
    public string? SendAddress { get; private set; }

    /// <summary>
    /// 收货公司Id
    /// </summary>
    public long DeliveryCompanyId { get; private set; }

    /// <summary>
    /// 收货人
    /// </summary>
    public string Deliveryer { get; private set; }

    /// <summary>
    /// 收货人电话(可空)
    /// </summary>
    public string? DeliveryerTelephone { get; private set; }

    /// <summary>
    /// 收货地区(可空)
    /// </summary>
    public string? DeliveryArea { get; private set; }

    /// <summary>
    /// 收货地址(可空)
    /// </summary>
    public string? DeliveryAddress { get; private set; }

    /// <summary>
    /// 出仓单项列表
    /// </summary>
    public List<LeaveWarehouseOrderItemPayload> LeaveWarehouseOrderItems { get; private set; }
}

/// <summary>
/// 添加出仓单命令处理器
/// </summary>
[TransientService]
public sealed class AddLeaveWarehouseOrderCommandHandler
    : ICommandHandler<AddLeaveWarehouseOrderCommand, long>
{
    private readonly LeaveWarehouseOrderFactory _factory;
    private readonly LeaveWarehouseOrderDomainService _domainService;
    private readonly ILeaveWarehouseOrderRepository _repository;

    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="factory">出仓单工厂</param>
    /// <param name="domainService">出仓单领域服务</param>
    /// <param name="repository">出仓单仓储</param>
    public AddLeaveWarehouseOrderCommandHandler(
        LeaveWarehouseOrderFactory factory,
        LeaveWarehouseOrderDomainService domainService,
        ILeaveWarehouseOrderRepository repository
    )
    {
        _factory = factory;
        _domainService = domainService;
        _repository = repository;
    }

    /// <summary>
    /// 处理添加出仓单命令
    /// </summary>
    /// <param name="command">命令</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>出仓单Id</returns>
    public async Task<long> HandleAsync(
        AddLeaveWarehouseOrderCommand command,
        CancellationToken cancellationToken = default
    )
    {
        if (command.ProductType.IsNullOrWhiteSpace())
        {
            throw new UserFriendlyException("产品类型不允许为空!");
        }
        if (command.Type.IsNullOrWhiteSpace())
        {
            throw new UserFriendlyException("类型不允许为空!");
        }

        LeaveWarehouseOrder model = await _factory.CreateAsync(
            command.ProductType,
            command.Type,
            command.CustomerGroupId,
            command.SendCompanyId,
            command.Sender,
            command.SenderTelephone,
            command.SendArea,
            command.SendAddress,
            command.DeliveryCompanyId,
            command.Deliveryer,
            command.DeliveryerTelephone,
            command.DeliveryArea,
            command.DeliveryAddress,
            cancellationToken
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
        await _repository.InsertAsync(model, autoSave: true, cancellationToken);
        return model.Id;
    }
}
