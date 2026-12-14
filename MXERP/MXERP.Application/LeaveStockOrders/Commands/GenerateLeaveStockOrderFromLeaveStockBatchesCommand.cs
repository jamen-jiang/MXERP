using MXERP.Domain.Common.Dtos;
using MXERP.Domain.LeaveStockOrders;
using Snow.DependencyInjection;
using Snow.Messaging;
using Snow.Users;

namespace MXERP.Application.LeaveStockOrders.Commands;

/// <summary>
/// 按出库批次批量生成出库单命令(对应 Java GenerateLeaveStockOrderFromLeaveStockBatchesCommand)
/// </summary>
public sealed class GenerateLeaveStockOrderFromLeaveStockBatchesCommand : ICommand<long>
{
    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="datas">出库批次载荷列表</param>
    public GenerateLeaveStockOrderFromLeaveStockBatchesCommand(List<GenerateLeaveStockOrderFromLeaveStockBatchPayload> datas)
    {
        Datas = datas ?? [];
    }

    /// <summary>
    /// 出库批次载荷列表
    /// </summary>
    public List<GenerateLeaveStockOrderFromLeaveStockBatchPayload> Datas { get; private set; }
}

/// <summary>
/// 按出库批次批量生成出库单命令处理器
/// </summary>
[TransientService]
public sealed class GenerateLeaveStockOrderFromLeaveStockBatchesCommandHandler
    : ICommandHandler<GenerateLeaveStockOrderFromLeaveStockBatchesCommand, long>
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
    public GenerateLeaveStockOrderFromLeaveStockBatchesCommandHandler(
        ILeaveStockOrderDomainService domainService,
        ILeaveStockOrderRepository repository,
        ICurrentUser currentUser)
    {
        _domainService = domainService;
        _repository = repository;
        _currentUser = currentUser;
    }

    /// <inheritdoc />
    public async Task<long> HandleAsync(GenerateLeaveStockOrderFromLeaveStockBatchesCommand command, CancellationToken cancellationToken)
    {
        List<GenerateLeaveStockOrderFromBatchData> datas = command.Datas
            .Select(x => new GenerateLeaveStockOrderFromBatchData(
                x.LeaveStockBatchId,
                x.SkuInfos.Select(s => new UniqueSkuInfoData(s.Id, s.SkuId, s.WarehouseId, s.Qty)).ToList()))
            .ToList();

        LeaveStockOrder model = await _domainService.GenerateFromLeaveStockBatchesAsync(
            datas,
            _currentUser.GetId(),
            _currentUser.UserName ?? string.Empty,
            cancellationToken);

        await _repository.InsertAsync(model, autoSave: true, cancellationToken);

        return model.Id;
    }
}
