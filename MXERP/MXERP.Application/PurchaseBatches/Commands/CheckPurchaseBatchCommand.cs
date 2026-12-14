using MXERP.Application.Abstractions.Locking;
using MXERP.Common.Consts;
using MXERP.Domain.PurchaseBatches;
using Snow.DependencyInjection;
using Snow.Exceptions;
using Snow.Messaging;
using Snow.Users;

namespace MXERP.Application.PurchaseBatches.Commands;

/// <summary>
/// 审核采购批次命令: 对应 Java 侧 CheckPurchaseBatchCommand
/// </summary>
public sealed class CheckPurchaseBatchCommand : ICommand
{
    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="id">采购批次Id</param>
    /// <param name="remark">备注(可空, 审核时作为采购单号写入)</param>
    public CheckPurchaseBatchCommand(long id, string? remark)
    {
        Id = id;
        Remark = remark;
    }

    /// <summary>
    /// 采购批次Id
    /// </summary>
    public long Id { get; private set; }

    /// <summary>
    /// 备注(可空)
    /// </summary>
    public string? Remark { get; private set; }
}

/// <summary>
/// 审核采购批次命令处理器
/// </summary>
[TransientService]
public sealed class CheckPurchaseBatchCommandHandler : ICommandHandler<CheckPurchaseBatchCommand>
{
    private readonly IPurchaseBatchRepository _repository;
    private readonly ICurrentUser _currentUser;

    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="repository">采购批次仓储</param>
    /// <param name="currentUser">当前用户</param>
    public CheckPurchaseBatchCommandHandler(IPurchaseBatchRepository repository, ICurrentUser currentUser)
    {
        _repository = repository;
        _currentUser = currentUser;
    }

    /// <inheritdoc />
    [DistributedLock(EntityConst.PurchaseBatch, "command.Id")]
    public async Task HandleAsync(CheckPurchaseBatchCommand command, CancellationToken cancellationToken = default)
    {
        PurchaseBatch model = await _repository.FindAsync(command.Id, cancellationToken)
            ?? throw new UserFriendlyException($"采购批次:{command.Id}不存在!");

        model.Check(_currentUser.GetId(), _currentUser.UserName ?? string.Empty, command.Remark);
        await _repository.UpdateAsync(model, autoSave: true, cancellationToken);
    }
}

