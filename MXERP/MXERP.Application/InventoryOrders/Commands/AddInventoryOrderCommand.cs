using MXERP.Application.Common.Commands;
using MXERP.Domain.Common.Dtos;
using MXERP.Domain.InventoryOrders;
using Snow.DependencyInjection;
using Snow.Messaging;

namespace MXERP.Application.InventoryOrders.Commands;

/// <summary>
/// 添加盘点单命令(对应 Java AddInventoryOrderCommand)
/// </summary>
/// <remarks>
/// 不 sealed: 修改命令在它基础上多一个 Id, 对应 Java 的 ModifyInventoryOrderCommand extends AddInventoryOrderCommand。
/// </remarks>
public class AddInventoryOrderCommand : ICommand<long>
{
    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="productType">产品类型(可空, 首尾空白会被去掉, 空串转 null)</param>
    /// <param name="remark">备注(可空)</param>
    /// <param name="skuInfos">项列表</param>
    public AddInventoryOrderCommand(string? productType, string? remark, List<SkuInfoPayload> skuInfos)
    {
        ProductType = productType.IsNullOrWhiteSpace() ? null : productType.Trim();
        Remark = remark;
        SkuInfos = skuInfos;
    }

    /// <summary>
    /// 产品类型(可空)
    /// </summary>
    public string? ProductType { get; private set; }

    /// <summary>
    /// 备注(可空)
    /// </summary>
    public string? Remark { get; private set; }

    /// <summary>
    /// 项列表
    /// </summary>
    public List<SkuInfoPayload> SkuInfos { get; private set; }
}

/// <summary>
/// 添加盘点单命令处理器
/// </summary>
[TransientService]
public sealed class AddInventoryOrderCommandHandler : ICommandHandler<AddInventoryOrderCommand, long>
{
    private readonly IInventoryOrderFactory _factory;
    private readonly IInventoryOrderDomainService _domainService;
    private readonly IInventoryOrderRepository _repository;

    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="factory">盘点单工厂</param>
    /// <param name="domainService">盘点单领域服务</param>
    /// <param name="repository">盘点单仓储</param>
    public AddInventoryOrderCommandHandler(
        IInventoryOrderFactory factory,
        IInventoryOrderDomainService domainService,
        IInventoryOrderRepository repository)
    {
        _factory = factory;
        _domainService = domainService;
        _repository = repository;
    }

    /// <inheritdoc />
    public async Task<long> HandleAsync(AddInventoryOrderCommand command, CancellationToken cancellationToken)
    {
        InventoryOrder model = await _factory.CreateAsync(command.ProductType ?? string.Empty, command.Remark, cancellationToken);

        List<SkuInfoData> skuInfos = command.SkuInfos
            .Select(x => new SkuInfoData(x.SkuId, x.WarehouseId, x.Qty))
            .ToList();

        await _domainService.SyncInventoryOrderItemsAsync(model, skuInfos, cancellationToken);
        await _repository.InsertAsync(model, autoSave: true, cancellationToken);

        return model.Id;
    }
}
