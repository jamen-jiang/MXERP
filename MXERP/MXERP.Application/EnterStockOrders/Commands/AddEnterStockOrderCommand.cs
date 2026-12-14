using MXERP.Application.Common.Commands;
using MXERP.Domain.Common.Dtos;
using MXERP.Domain.EnterStockOrders;
using Snow.DependencyInjection;
using Snow.Messaging;

namespace MXERP.Application.EnterStockOrders.Commands;

/// <summary>
/// 添加入库单命令(对应 Java AddEnterStockOrderCommand)
/// </summary>
/// <remarks>
/// 不 sealed: 修改命令在它基础上多一个 Id, 对应 Java 的 ModifyEnterStockOrderCommand extends AddEnterStockOrderCommand。
/// </remarks>
public class AddEnterStockOrderCommand : ICommand<string>
{
    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="productType">产品类型</param>
    /// <param name="businessType">业务类型</param>
    /// <param name="remark">备注(可空)</param>
    /// <param name="skuInfos">项列表</param>
    public AddEnterStockOrderCommand(string productType, string businessType, string? remark, List<SkuInfoPayload> skuInfos)
    {
        ProductType = productType;
        BusinessType = businessType;
        Remark = remark;
        SkuInfos = skuInfos ?? [];
    }

    /// <summary>
    /// 产品类型
    /// </summary>
    public string ProductType { get; private set; }

    /// <summary>
    /// 业务类型
    /// </summary>
    public string BusinessType { get; private set; }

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
/// 添加入库单命令处理器
/// </summary>
[TransientService]
public sealed class AddEnterStockOrderCommandHandler : ICommandHandler<AddEnterStockOrderCommand, string>
{
    private readonly IEnterStockOrderFactory _factory;
    private readonly IEnterStockOrderDomainService _domainService;
    private readonly IEnterStockOrderRepository _repository;

    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="factory">入库单工厂</param>
    /// <param name="domainService">入库单领域服务</param>
    /// <param name="repository">入库单仓储</param>
    public AddEnterStockOrderCommandHandler(
        IEnterStockOrderFactory factory,
        IEnterStockOrderDomainService domainService,
        IEnterStockOrderRepository repository)
    {
        _factory = factory;
        _domainService = domainService;
        _repository = repository;
    }

    /// <inheritdoc />
    public async Task<string> HandleAsync(AddEnterStockOrderCommand command, CancellationToken cancellationToken)
    {
        EnterStockOrder model = await _factory.CreateAsync(
            command.ProductType,
            null,
            command.BusinessType,
            command.Remark,
            cancellationToken);

        List<SkuInfoData> skuInfos = command.SkuInfos
            .Select(x => new SkuInfoData(x.SkuId, x.WarehouseId, x.Qty))
            .ToList();

        await _domainService.SyncEnterStockOrderItemsAsync(model, skuInfos, cancellationToken);
        await _repository.InsertAsync(model, autoSave: true, cancellationToken);

        return model.Number;
    }
}
