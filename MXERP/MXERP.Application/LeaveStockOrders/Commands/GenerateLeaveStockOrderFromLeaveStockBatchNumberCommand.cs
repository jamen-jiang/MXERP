using MXERP.Domain.LeaveStockOrders;
using Snow.DependencyInjection;
using Snow.Messaging;
using Snow.Users;

namespace MXERP.Application.LeaveStockOrders.Commands;

/// <summary>
/// 按出库批次号生成出库单命令(对应 Java GenerateLeaveStockOrderFromLeaveStockBatchNumberCommand)
/// </summary>
public sealed class GenerateLeaveStockOrderFromLeaveStockBatchNumberCommand : ICommand<long>
{
    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="batchNumber">出库批次号</param>
    public GenerateLeaveStockOrderFromLeaveStockBatchNumberCommand(string batchNumber)
    {
        BatchNumber = batchNumber;
    }

    /// <summary>
    /// 出库批次号
    /// </summary>
    public string BatchNumber { get; private set; }
}

/// <summary>
/// 按出库批次号生成出库单命令处理器
/// </summary>
[TransientService]
public sealed class GenerateLeaveStockOrderFromLeaveStockBatchNumberCommandHandler
    : ICommandHandler<GenerateLeaveStockOrderFromLeaveStockBatchNumberCommand, long>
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
    public GenerateLeaveStockOrderFromLeaveStockBatchNumberCommandHandler(
        ILeaveStockOrderDomainService domainService,
        ILeaveStockOrderRepository repository,
        ICurrentUser currentUser)
    {
        _domainService = domainService;
        _repository = repository;
        _currentUser = currentUser;
    }

    /// <inheritdoc />
    public async Task<long> HandleAsync(GenerateLeaveStockOrderFromLeaveStockBatchNumberCommand command, CancellationToken cancellationToken)
    {
        LeaveStockOrder model = await _domainService.GenerateFromLeaveStockBatchNumberAsync(
            command.BatchNumber,
            _currentUser.GetId(),
            _currentUser.UserName ?? string.Empty,
            cancellationToken);

        await _repository.InsertAsync(model, autoSave: true, cancellationToken);

        return model.Id;
    }
}
