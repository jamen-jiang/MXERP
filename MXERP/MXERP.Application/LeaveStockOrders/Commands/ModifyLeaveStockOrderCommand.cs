using MXERP.Application.Common.Commands;
using MXERP.Application.Abstractions.Locking;
using MXERP.Common.Consts;
using MXERP.Domain.Common.Dtos;
using MXERP.Domain.LeaveStockOrders;
using Snow.DependencyInjection;
using Snow.Exceptions;
using Snow.Messaging;

namespace MXERP.Application.LeaveStockOrders.Commands;

/// <summary>
/// 修改出库单命令(对应 Java ModifyLeaveStockOrderCommand extends AddLeaveStockOrderCommand)
/// </summary>
public sealed class ModifyLeaveStockOrderCommand : AddLeaveStockOrderCommand
{
    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="id">出库单Id</param>
    /// <param name="productType">产品类型</param>
    /// <param name="businessType">业务类型</param>
    /// <param name="remark">备注(可空)</param>
    /// <param name="skuInfos">项列表</param>
    public ModifyLeaveStockOrderCommand(long id, string productType, string businessType, string? remark, List<SkuInfoPayload> skuInfos)
        : base(productType, businessType, remark, skuInfos)
    {
        Id = id;
    }

    /// <summary>
    /// 出库单Id
    /// </summary>
    public long Id { get; private set; }
}

/// <summary>
/// 修改出库单命令处理器
/// </summary>
[TransientService]
public sealed class ModifyLeaveStockOrderCommandHandler : ICommandHandler<ModifyLeaveStockOrderCommand, string>
{
    private readonly ILeaveStockOrderDomainService _domainService;
    private readonly ILeaveStockOrderRepository _repository;

    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="domainService">出库单领域服务</param>
    /// <param name="repository">出库单仓储</param>
    public ModifyLeaveStockOrderCommandHandler(ILeaveStockOrderDomainService domainService, ILeaveStockOrderRepository repository)
    {
        _domainService = domainService;
        _repository = repository;
    }

    /// <inheritdoc />
    [DistributedLock(EntityConst.LeaveStockOrder, "command.Id")]
    public async Task<string> HandleAsync(ModifyLeaveStockOrderCommand command, CancellationToken cancellationToken)
    {
        LeaveStockOrder model = await _repository.FindAsync(command.Id, cancellationToken)
            ?? throw new UserFriendlyException($"出库单{command.Id}不存在!");

        model.Modify(command.BusinessType, command.Remark);

        List<SkuInfoData> skuInfos = command.SkuInfos
            .Select(x => new SkuInfoData(x.SkuId, x.WarehouseId, x.Qty))
            .ToList();

        await _domainService.SyncLeaveStockOrderItemsAsync(model, skuInfos, cancellationToken);
        await _repository.UpdateAsync(model, autoSave: true, cancellationToken);

        return model.Number;
    }
}
