using MXERP.Application.Abstractions.Locking;
using MXERP.Common.Consts;
using MXERP.Domain.SalesSpuOtherAssignItems;
using Snow.DependencyInjection;
using Snow.Messaging;

namespace MXERP.Application.SalesSpuOtherAssignItems.Commands;

/// <summary>
/// 修改销售产品其他分配项命令
/// </summary>
public sealed class ModifySalesSpuOtherAssignItemCommand : AddSalesSpuOtherAssignItemCommand
{
    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="id">分配项Id</param>
    /// <param name="salesSpuId">销售产品Id</param>
    /// <param name="coating">焗色</param>
    /// <param name="spuId">产品Id</param>
    /// <param name="warehouseId">仓库Id</param>
    public ModifySalesSpuOtherAssignItemCommand(long id, long salesSpuId, string coating, long spuId, long warehouseId)
        : base(salesSpuId, coating, spuId, warehouseId)
    {
        Id = id;
    }

    /// <summary>
    /// 分配项Id
    /// </summary>
    public long Id { get; private set; }
}

/// <summary>
/// 修改销售产品其他分配项命令处理器
/// </summary>
[TransientService]
public sealed class ModifySalesSpuOtherAssignItemCommandHandler : ICommandHandler<ModifySalesSpuOtherAssignItemCommand, long>
{
    private readonly ISalesSpuOtherAssignItemDomainService _domainService;
    private readonly ISalesSpuOtherAssignItemRepository _repository;

    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="domainService">销售产品其他分配项领域服务</param>
    /// <param name="repository">销售产品其他分配项仓储</param>
    public ModifySalesSpuOtherAssignItemCommandHandler(ISalesSpuOtherAssignItemDomainService domainService, ISalesSpuOtherAssignItemRepository repository)
    {
        _domainService = domainService;
        _repository = repository;
    }

    /// <inheritdoc />
    [DistributedLock(EntityConst.SalesSpuOtherAssignItem, "command.Id")]
    public async Task<long> HandleAsync(ModifySalesSpuOtherAssignItemCommand command, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(command);

        SalesSpuOtherAssignItem model = await _domainService.ModifyAsync(command.Id, command.SalesSpuId, command.Coating, command.SpuId, command.WarehouseId, cancellationToken);
        await _repository.UpdateAsync(model, autoSave: true, cancellationToken);
        return model.Id;
    }
}
