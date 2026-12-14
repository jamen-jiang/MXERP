using MXERP.Application.Common.Commands;
using MXERP.Application.Abstractions.Locking;
using MXERP.Common.Consts;
using MXERP.Domain.Common.Dtos;
using MXERP.Domain.LeaveStockOrders;
using Snow.DependencyInjection;
using Snow.Messaging;
using Snow.Users;

namespace MXERP.Application.LeaveStockOrders.Commands;

/// <summary>
/// 生成红冲出库单命令(对应 Java GenerateRedLeaveStockOrderCommand)
/// </summary>
public sealed class GenerateRedLeaveStockOrderCommand : ICommand<long>
{
    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="leaveStockOrderId">原出库单Id</param>
    /// <param name="remark">备注(可空)</param>
    /// <param name="skuInfos">项列表</param>
    public GenerateRedLeaveStockOrderCommand(long leaveStockOrderId, string? remark, List<SkuInfoPayload> skuInfos)
    {
        LeaveStockOrderId = leaveStockOrderId;
        Remark = remark;
        SkuInfos = skuInfos ?? [];
    }

    /// <summary>
    /// 原出库单Id
    /// </summary>
    public long LeaveStockOrderId { get; private set; }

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
/// 生成红冲出库单命令处理器
/// </summary>
[TransientService]
public sealed class GenerateRedLeaveStockOrderCommandHandler : ICommandHandler<GenerateRedLeaveStockOrderCommand, long>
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
    public GenerateRedLeaveStockOrderCommandHandler(
        ILeaveStockOrderDomainService domainService,
        ILeaveStockOrderRepository repository,
        ICurrentUser currentUser)
    {
        _domainService = domainService;
        _repository = repository;
        _currentUser = currentUser;
    }

    /// <inheritdoc />
    [DistributedLock(EntityConst.LeaveStockOrder, "command.LeaveStockOrderId")]
    public async Task<long> HandleAsync(GenerateRedLeaveStockOrderCommand command, CancellationToken cancellationToken)
    {
        List<SkuInfoData> skuInfos = command.SkuInfos
            .Select(x => new SkuInfoData(x.SkuId, x.WarehouseId, x.Qty))
            .ToList();

        LeaveStockOrder model = await _domainService.GenerateAsync(
            command.LeaveStockOrderId,
            command.Remark,
            skuInfos,
            _currentUser.GetId(),
            _currentUser.UserName ?? string.Empty,
            cancellationToken);

        await _repository.InsertAsync(model, autoSave: true, cancellationToken);

        return model.Id;
    }
}
