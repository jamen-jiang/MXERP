using MXERP.Application.Common.Commands;
using MXERP.Application.Abstractions.Locking;
using MXERP.Common.Consts;
using MXERP.Domain.Common.Dtos;
using MXERP.Domain.InventoryOrders;
using Snow.DependencyInjection;
using Snow.Exceptions;
using Snow.Messaging;

namespace MXERP.Application.InventoryOrders.Commands;

/// <summary>
/// 修改盘点单命令(对应 Java ModifyInventoryOrderCommand extends AddInventoryOrderCommand)
/// </summary>
public sealed class ModifyInventoryOrderCommand : AddInventoryOrderCommand
{
    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="id">盘点单Id</param>
    /// <param name="productType">产品类型(可空)</param>
    /// <param name="remark">备注(可空)</param>
    /// <param name="skuInfos">项列表</param>
    public ModifyInventoryOrderCommand(long id, string? productType, string? remark, List<SkuInfoPayload> skuInfos)
        : base(productType, remark, skuInfos)
    {
        Id = id;
    }

    /// <summary>
    /// 盘点单Id
    /// </summary>
    public long Id { get; private set; }
}

/// <summary>
/// 修改盘点单命令处理器
/// </summary>
[TransientService]
public sealed class ModifyInventoryOrderCommandHandler : ICommandHandler<ModifyInventoryOrderCommand, long>
{
    private readonly IInventoryOrderDomainService _domainService;
    private readonly IInventoryOrderRepository _repository;

    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="domainService">盘点单领域服务</param>
    /// <param name="repository">盘点单仓储</param>
    public ModifyInventoryOrderCommandHandler(IInventoryOrderDomainService domainService, IInventoryOrderRepository repository)
    {
        _domainService = domainService;
        _repository = repository;
    }

    /// <inheritdoc />
    [DistributedLock(EntityConst.InventoryOrder, "command.Id")]
    public async Task<long> HandleAsync(ModifyInventoryOrderCommand command, CancellationToken cancellationToken)
    {
        InventoryOrder model = await _repository.FindAsync(command.Id, cancellationToken)
            ?? throw new UserFriendlyException($"盘点单:{command.Id}不存在!");

        model.Modify(command.Remark);

        List<SkuInfoData> skuInfos = command.SkuInfos
            .Select(x => new SkuInfoData(x.SkuId, x.WarehouseId, x.Qty))
            .ToList();

        await _domainService.SyncInventoryOrderItemsAsync(model, skuInfos, cancellationToken);
        await _repository.UpdateAsync(model, autoSave: true, cancellationToken);

        return model.Id;
    }
}
