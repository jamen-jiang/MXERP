using MXERP.Application.Common.Commands;
using MXERP.Domain.Common.Dtos;
using MXERP.Domain.LeaveStockOrders;
using Snow.DependencyInjection;
using Snow.Messaging;

namespace MXERP.Application.LeaveStockOrders.Commands;

/// <summary>
/// 添加出库单命令(对应 Java AddLeaveStockOrderCommand)
/// </summary>
/// <remarks>
/// 不 sealed: 修改命令在它基础上多一个 Id, 对应 Java 的 ModifyLeaveStockOrderCommand extends AddLeaveStockOrderCommand。
/// </remarks>
public class AddLeaveStockOrderCommand : ICommand<string>
{
    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="productType">产品类型</param>
    /// <param name="businessType">业务类型</param>
    /// <param name="remark">备注(可空)</param>
    /// <param name="skuInfos">项列表</param>
    public AddLeaveStockOrderCommand(string productType, string businessType, string? remark, List<SkuInfoPayload> skuInfos)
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
/// 添加出库单命令处理器
/// </summary>
[TransientService]
public sealed class AddLeaveStockOrderCommandHandler : ICommandHandler<AddLeaveStockOrderCommand, string>
{
    private readonly ILeaveStockOrderFactory _factory;
    private readonly ILeaveStockOrderDomainService _domainService;
    private readonly ILeaveStockOrderRepository _repository;

    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="factory">出库单工厂</param>
    /// <param name="domainService">出库单领域服务</param>
    /// <param name="repository">出库单仓储</param>
    public AddLeaveStockOrderCommandHandler(
        ILeaveStockOrderFactory factory,
        ILeaveStockOrderDomainService domainService,
        ILeaveStockOrderRepository repository)
    {
        _factory = factory;
        _domainService = domainService;
        _repository = repository;
    }

    /// <inheritdoc />
    public async Task<string> HandleAsync(AddLeaveStockOrderCommand command, CancellationToken cancellationToken)
    {
        LeaveStockOrder model = await _factory.CreateAsync(
            command.ProductType,
            null,
            command.BusinessType,
            command.Remark,
            cancellationToken);

        List<SkuInfoData> skuInfos = command.SkuInfos
            .Select(x => new SkuInfoData(x.SkuId, x.WarehouseId, x.Qty))
            .ToList();

        await _domainService.SyncLeaveStockOrderItemsAsync(model, skuInfos, cancellationToken);
        await _repository.InsertAsync(model, autoSave: true, cancellationToken);

        return model.Number;
    }
}
