using MXERP.Domain.SalesSpuOtherAssignItems;
using Snow.DependencyInjection;
using Snow.Messaging;

namespace MXERP.Application.SalesSpuOtherAssignItems.Commands;

/// <summary>
/// 添加销售产品其他分配项命令
/// </summary>
public class AddSalesSpuOtherAssignItemCommand : ICommand<long>
{
    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="salesSpuId">销售产品Id</param>
    /// <param name="coating">焗色</param>
    /// <param name="spuId">产品Id</param>
    /// <param name="warehouseId">仓库Id</param>
    public AddSalesSpuOtherAssignItemCommand(long salesSpuId, string coating, long spuId, long warehouseId)
    {
        SalesSpuId = salesSpuId;
        Coating = coating;
        SpuId = spuId;
        WarehouseId = warehouseId;
    }

    /// <summary>
    /// 销售产品Id
    /// </summary>
    public long SalesSpuId { get; private set; }

    /// <summary>
    /// 焗色
    /// </summary>
    public string Coating { get; private set; }

    /// <summary>
    /// 产品Id
    /// </summary>
    public long SpuId { get; private set; }

    /// <summary>
    /// 仓库Id
    /// </summary>
    public long WarehouseId { get; private set; }
}

/// <summary>
/// 添加销售产品其他分配项命令处理器
/// </summary>
[TransientService]
public sealed class AddSalesSpuOtherAssignItemCommandHandler : ICommandHandler<AddSalesSpuOtherAssignItemCommand, long>
{
    private readonly ISalesSpuOtherAssignItemFactory _factory;
    private readonly ISalesSpuOtherAssignItemRepository _repository;

    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="factory">销售产品其他分配项工厂</param>
    /// <param name="repository">销售产品其他分配项仓储</param>
    public AddSalesSpuOtherAssignItemCommandHandler(ISalesSpuOtherAssignItemFactory factory, ISalesSpuOtherAssignItemRepository repository)
    {
        _factory = factory;
        _repository = repository;
    }

    /// <inheritdoc />
    public async Task<long> HandleAsync(AddSalesSpuOtherAssignItemCommand command, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(command);

        SalesSpuOtherAssignItem model = await _factory.GenerateAsync(command.SalesSpuId, command.Coating, command.SpuId, command.WarehouseId, cancellationToken);
        await _repository.InsertAsync(model, autoSave: true, cancellationToken);
        return model.Id;
    }
}
