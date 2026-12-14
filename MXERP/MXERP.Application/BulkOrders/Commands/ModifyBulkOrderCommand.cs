using MXERP.Domain.BulkOrderItems;
using MXERP.Domain.BulkOrders;
using MXERP.Domain.CustomersSpus;
using MXERP.Domain.SalesSpus;
using Snow.DependencyInjection;
using Snow.Exceptions;
using Snow.Messaging;

namespace MXERP.Application.BulkOrders.Commands;

/// <summary>
/// 修改批量订单命令(对应 Java ModifyBulkOrderCommand)
/// </summary>
public sealed class ModifyBulkOrderCommand : AddBulkOrderCommand
{
    /// <summary>
    /// 构造器
    /// </summary>
    public ModifyBulkOrderCommand()
    {
    }

    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="id">批量订单Id</param>
    /// <param name="productType">产品类型</param>
    /// <param name="storeId">门店Id</param>
    /// <param name="companyId">公司Id</param>
    /// <param name="customerOrderNumber">客户单号</param>
    /// <param name="customerPONumber">客户PO号(可空)</param>
    /// <param name="orderRef">公司订单编号(可空)</param>
    /// <param name="customerSerialNumber">客户流水号(可空)</param>
    /// <param name="transportWay">运输方式(可空)</param>
    /// <param name="deliveryOn">预出货时间(可空)</param>
    /// <param name="remark">备注(可空)</param>
    /// <param name="bulkOrderItems">批量订单项列表(可空)</param>
    public ModifyBulkOrderCommand(long id, string productType, long storeId, long companyId, string customerOrderNumber, string? customerPONumber, string? orderRef, string? customerSerialNumber, string? transportWay, DateTime? deliveryOn, string? remark, List<BulkOrderItemPayload>? bulkOrderItems)
        : base(productType, storeId, companyId, customerOrderNumber, customerPONumber, orderRef, customerSerialNumber, transportWay, deliveryOn, remark, bulkOrderItems)
    {
        Id = id;
    }

    /// <summary>
    /// 批量订单Id
    /// </summary>
    public long Id { get; set; }
}

/// <summary>
/// 修改批量订单命令处理器
/// </summary>
[TransientService]
public sealed class ModifyBulkOrderCommandHandler : ICommandHandler<ModifyBulkOrderCommand, string>
{
    private readonly IBulkOrderDomainService _bulkOrderDomainService;
    private readonly IBulkOrderItemDomainService _bulkOrderItemDomainService;
    private readonly IBulkOrderRepository _bulkOrderRepository;
    private readonly IBulkOrderItemRepository _bulkOrderItemRepository;
    private readonly ISalesSpuRepository _salesSpuRepository;
    private readonly ICustomerSpuRepository _customerSpuRepository;

    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="bulkOrderDomainService">批量订单领域服务</param>
    /// <param name="bulkOrderItemDomainService">批量订单项领域服务</param>
    /// <param name="bulkOrderRepository">批量订单仓储</param>
    /// <param name="bulkOrderItemRepository">批量订单项仓储</param>
    /// <param name="salesSpuRepository">销售产品仓储</param>
    /// <param name="customerSpuRepository">客人产品仓储</param>
    public ModifyBulkOrderCommandHandler(IBulkOrderDomainService bulkOrderDomainService, IBulkOrderItemDomainService bulkOrderItemDomainService, IBulkOrderRepository bulkOrderRepository, IBulkOrderItemRepository bulkOrderItemRepository, ISalesSpuRepository salesSpuRepository, ICustomerSpuRepository customerSpuRepository)
    {
        _bulkOrderDomainService = bulkOrderDomainService;
        _bulkOrderItemDomainService = bulkOrderItemDomainService;
        _bulkOrderRepository = bulkOrderRepository;
        _bulkOrderItemRepository = bulkOrderItemRepository;
        _salesSpuRepository = salesSpuRepository;
        _customerSpuRepository = customerSpuRepository;
    }

    /// <inheritdoc />
    public async Task<string> HandleAsync(ModifyBulkOrderCommand command, CancellationToken cancellationToken)
    {
        double totalQty = command.BulkOrderItems.SelectMany(x => x.SkuInfos).Sum(x => x.Qty);

        BulkOrder model = await _bulkOrderDomainService.ModifyAsync(
            command.Id,
            command.CustomerOrderNumber,
            command.CustomerPONumber,
            command.OrderRef,
            command.CustomerSerialNumber,
            command.TransportWay,
            command.DeliveryOn,
            totalQty,
            command.Remark,
            cancellationToken);

        await _bulkOrderRepository.UpdateAsync(model, autoSave: true, cancellationToken);

        List<BulkOrderItem> existingItems = await _bulkOrderItemRepository.GetListByBulkOrderIdAsync(model.Id, cancellationToken);
        Dictionary<long, BulkOrderItem> itemMap = [];
        foreach (BulkOrderItem existing in existingItems)
        {
            if (!itemMap.ContainsKey(existing.SalesSpuId))
            {
                itemMap[existing.SalesSpuId] = existing;
            }
        }

        HashSet<long> keepSalesSpuIds = [];
        foreach (BulkOrderItemPayload itemPayload in command.BulkOrderItems)
        {
            SalesSpu salesSpu = await _salesSpuRepository.GetWithDetailsAsync(itemPayload.SalesSpuId, cancellationToken)
                ?? throw new UserFriendlyException($"销售产品{itemPayload.SalesSpuId}不存在!");

            keepSalesSpuIds.Add(salesSpu.Id);

            long? customerSpuId = itemPayload.CustomerSpuId;
            string? customerSpuCode = null;
            if (customerSpuId is not null)
            {
                CustomerSpu customerSpu = await _customerSpuRepository.FindAsync(customerSpuId.Value, cancellationToken)
                    ?? throw new UserFriendlyException($"客人产品{customerSpuId}不存在!");
                customerSpuCode = customerSpu.Code;
            }

            SalesSpuAssignItem assignItem = salesSpu.GetDefaultAssignItem();

            if (itemMap.TryGetValue(salesSpu.Id, out BulkOrderItem? existingItem))
            {
                BulkOrderItem item = await _bulkOrderItemDomainService.ModifyAsync(
                    existingItem.Id,
                    customerSpuId,
                    customerSpuCode,
                    itemPayload.PacketInfo,
                    itemPayload.Remark,
                    itemPayload.AttachmentIds,
                    null,
                    cancellationToken);

                AddBulkOrderCommandHandler.ValidateEndProductSize(salesSpu, itemPayload);

                await _bulkOrderItemDomainService.SyncSalesSkusAsync(item, itemPayload.ToSalesSkuData(), cancellationToken);
                await _bulkOrderItemRepository.UpdateAsync(item, autoSave: true, cancellationToken);
            }
            else
            {
                BulkOrderItem item = await _bulkOrderItemDomainService.CreateAsync(
                    model.Id,
                    salesSpu.Id,
                    salesSpu.Code,
                    customerSpuId,
                    customerSpuCode,
                    assignItem.SpuId,
                    assignItem.WarehouseId,
                    itemPayload.PacketInfo,
                    itemPayload.Remark,
                    itemPayload.AttachmentIds,
                    itemPayload.Attachments,
                    cancellationToken);

                AddBulkOrderCommandHandler.ValidateEndProductSize(salesSpu, itemPayload);

                await _bulkOrderItemDomainService.SyncSalesSkusAsync(item, itemPayload.ToSalesSkuData(), cancellationToken);
                await _bulkOrderItemRepository.InsertAsync(item, autoSave: true, cancellationToken);
            }
        }

        foreach (BulkOrderItem existing in existingItems)
        {
            if (keepSalesSpuIds.Contains(existing.SalesSpuId))
            {
                continue;
            }

            existing.Delete();
            await _bulkOrderItemRepository.UpdateAsync(existing, autoSave: true, cancellationToken);
        }

        return model.Number;
    }
}
