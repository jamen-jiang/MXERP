using MXERP.Domain.LeaveStockOrders;
using Snow.DependencyInjection;
using Snow.Messaging;
using Snow.Users;

namespace MXERP.Application.LeaveStockOrders.Commands;

/// <summary>
/// 按散镜订单批次生成出库单命令(对应 Java GenerateLeaveStockOrderFromRetailOrderBatchCommand)
/// </summary>
public sealed class GenerateLeaveStockOrderFromRetailOrderBatchCommand : ICommand<List<long>>
{
    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="number">散镜订单号</param>
    /// <param name="retailOrderItemIdR">散镜订单项Id(右眼)</param>
    /// <param name="spuIdR">产品Id(右眼)</param>
    /// <param name="warehouseIdR">仓库Id(右眼)</param>
    /// <param name="retailOrderItemIdL">散镜订单项Id(左眼)</param>
    /// <param name="spuIdL">产品Id(左眼)</param>
    /// <param name="warehouseIdL">仓库Id(左眼)</param>
    public GenerateLeaveStockOrderFromRetailOrderBatchCommand(
        string number,
        long retailOrderItemIdR,
        long spuIdR,
        long warehouseIdR,
        long retailOrderItemIdL,
        long spuIdL,
        long warehouseIdL)
    {
        Number = number;
        RetailOrderItemIdR = retailOrderItemIdR;
        SpuIdR = spuIdR;
        WarehouseIdR = warehouseIdR;
        RetailOrderItemIdL = retailOrderItemIdL;
        SpuIdL = spuIdL;
        WarehouseIdL = warehouseIdL;
    }

    /// <summary>
    /// 散镜订单号
    /// </summary>
    public string Number { get; private set; }

    /// <summary>
    /// 散镜订单项Id(右眼)
    /// </summary>
    public long RetailOrderItemIdR { get; private set; }

    /// <summary>
    /// 产品Id(右眼)
    /// </summary>
    public long SpuIdR { get; private set; }

    /// <summary>
    /// 仓库Id(右眼)
    /// </summary>
    public long WarehouseIdR { get; private set; }

    /// <summary>
    /// 散镜订单项Id(左眼)
    /// </summary>
    public long RetailOrderItemIdL { get; private set; }

    /// <summary>
    /// 产品Id(左眼)
    /// </summary>
    public long SpuIdL { get; private set; }

    /// <summary>
    /// 仓库Id(左眼)
    /// </summary>
    public long WarehouseIdL { get; private set; }
}

/// <summary>
/// 按散镜订单批次生成出库单命令处理器
/// </summary>
[TransientService]
public sealed class GenerateLeaveStockOrderFromRetailOrderBatchCommandHandler
    : ICommandHandler<GenerateLeaveStockOrderFromRetailOrderBatchCommand, List<long>>
{
    private readonly ILeaveStockOrderDomainService _domainService;
    private readonly ILeaveStockOrderRepository _repository;
    private readonly ICurrentUser _currentUser;

    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="domainService">出库单领域服务</param>
    /// <param name="repository">出库单仓储</param>
    /// <param name="currentUser">当前用户</param>
    public GenerateLeaveStockOrderFromRetailOrderBatchCommandHandler(
        ILeaveStockOrderDomainService domainService,
        ILeaveStockOrderRepository repository,
        ICurrentUser currentUser)
    {
        _domainService = domainService;
        _repository = repository;
        _currentUser = currentUser;
    }

    /// <inheritdoc />
    public async Task<List<long>> HandleAsync(GenerateLeaveStockOrderFromRetailOrderBatchCommand command, CancellationToken cancellationToken)
    {
        List<LeaveStockOrder> models = await _domainService.GenerateFromRetailOrderBatchAsync(
            command.Number,
            command.RetailOrderItemIdR,
            command.SpuIdR,
            command.WarehouseIdR,
            command.RetailOrderItemIdL,
            command.SpuIdL,
            command.WarehouseIdL,
            _currentUser.GetId(),
            _currentUser.UserName ?? string.Empty,
            cancellationToken);

        List<long> ids = [];
        foreach (LeaveStockOrder model in models)
        {
            await _repository.InsertAsync(model, autoSave: true, cancellationToken);
            ids.Add(model.Id);
        }

        return ids;
    }
}
