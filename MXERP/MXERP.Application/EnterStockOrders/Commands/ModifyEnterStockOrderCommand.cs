using MXERP.Application.Common.Commands;
using MXERP.Application.Abstractions.Locking;
using MXERP.Common.Consts;
using MXERP.Domain.Common.Dtos;
using MXERP.Domain.EnterStockOrders;
using Snow.DependencyInjection;
using Snow.Exceptions;
using Snow.Messaging;

namespace MXERP.Application.EnterStockOrders.Commands;

/// <summary>
/// 修改入库单命令(对应 Java ModifyEnterStockOrderCommand extends AddEnterStockOrderCommand)
/// </summary>
public sealed class ModifyEnterStockOrderCommand : AddEnterStockOrderCommand
{
    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="id">入库单Id</param>
    /// <param name="productType">产品类型</param>
    /// <param name="businessType">业务类型</param>
    /// <param name="remark">备注(可空)</param>
    /// <param name="skuInfos">项列表</param>
    public ModifyEnterStockOrderCommand(long id, string productType, string businessType, string? remark, List<SkuInfoPayload> skuInfos)
        : base(productType, businessType, remark, skuInfos)
    {
        Id = id;
    }

    /// <summary>
    /// 入库单Id
    /// </summary>
    public long Id { get; private set; }
}

/// <summary>
/// 修改入库单命令处理器
/// </summary>
[TransientService]
public sealed class ModifyEnterStockOrderCommandHandler : ICommandHandler<ModifyEnterStockOrderCommand, string>
{
    private readonly IEnterStockOrderDomainService _domainService;
    private readonly IEnterStockOrderRepository _repository;

    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="domainService">入库单领域服务</param>
    /// <param name="repository">入库单仓储</param>
    public ModifyEnterStockOrderCommandHandler(IEnterStockOrderDomainService domainService, IEnterStockOrderRepository repository)
    {
        _domainService = domainService;
        _repository = repository;
    }

    /// <inheritdoc />
    [DistributedLock(EntityConst.EnterStockOrder, "command.Id")]
    public async Task<string> HandleAsync(ModifyEnterStockOrderCommand command, CancellationToken cancellationToken)
    {
        EnterStockOrder model = await _repository.FindAsync(command.Id, cancellationToken)
            ?? throw new UserFriendlyException($"入库单{command.Id}不存在!");

        model.Modify(command.BusinessType, command.Remark);

        List<SkuInfoData> skuInfos = command.SkuInfos
            .Select(x => new SkuInfoData(x.SkuId, x.WarehouseId, x.Qty))
            .ToList();

        await _domainService.SyncEnterStockOrderItemsAsync(model, skuInfos, cancellationToken);
        await _repository.UpdateAsync(model, autoSave: true, cancellationToken);

        return model.Number;
    }
}
