using MXERP.Application.Abstractions.Locking;
using MXERP.Common.Consts;
using MXERP.Domain.BulkOrders;
using Snow.DependencyInjection;
using Snow.Messaging;
using Snow.Users;

namespace MXERP.Application.BulkOrders.Commands;

/// <summary>
/// 取消批量订单命令(对应 Java CancelBulkOrderCommand)
/// </summary>
public sealed class CancelBulkOrderCommand : ICommand
{
    /// <summary>
    /// 构造器
    /// </summary>
    public CancelBulkOrderCommand()
    {
    }

    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="id">批量订单Id</param>
    /// <param name="remark">备注(可空)</param>
    public CancelBulkOrderCommand(long id, string? remark)
    {
        Id = id;
        Remark = remark;
    }

    /// <summary>
    /// 批量订单Id
    /// </summary>
    public long Id { get; set; }

    /// <summary>
    /// 备注(可空)
    /// </summary>
    public string? Remark { get; set; }
}

/// <summary>
/// 取消批量订单命令处理器
/// </summary>
[TransientService]
public sealed class CancelBulkOrderCommandHandler : ICommandHandler<CancelBulkOrderCommand>
{
    private readonly IBulkOrderDomainService _bulkOrderDomainService;
    private readonly IBulkOrderRepository _bulkOrderRepository;
    private readonly ICurrentUser _currentUser;

    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="bulkOrderDomainService">批量订单领域服务</param>
    /// <param name="bulkOrderRepository">批量订单仓储</param>
    /// <param name="currentUser">当前用户</param>
    public CancelBulkOrderCommandHandler(IBulkOrderDomainService bulkOrderDomainService, IBulkOrderRepository bulkOrderRepository, ICurrentUser currentUser)
    {
        _bulkOrderDomainService = bulkOrderDomainService;
        _bulkOrderRepository = bulkOrderRepository;
        _currentUser = currentUser;
    }

    /// <inheritdoc />
    [DistributedLock(EntityConst.BulkOrder, "command.Id")]
    public async Task HandleAsync(CancelBulkOrderCommand command, CancellationToken cancellationToken = default)
    {
        BulkOrder model = await _bulkOrderDomainService.CancelAsync(
            command.Id,
            _currentUser.GetId(),
            _currentUser.UserName ?? string.Empty,
            command.Remark,
            cancellationToken);

        await _bulkOrderRepository.UpdateAsync(model, autoSave: true, cancellationToken);
    }
}
