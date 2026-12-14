using MXERP.Application.Abstractions.Locking;
using MXERP.Common.Consts;
using MXERP.Domain.PurchaseBatches;
using Snow.DependencyInjection;
using Snow.Messaging;

namespace MXERP.Application.PurchaseBatches.Commands;

/// <summary>
/// 弃审采购批次命令: 对应 Java 侧 UnCheckPurchaseBatchCommand
/// </summary>
/// <remarks>
/// 与 Java 一致: 判空、已生成出库批次校验都交给领域服务, 处理器只负责保存。
/// </remarks>
public sealed class UnCheckPurchaseBatchCommand : ICommand
{
    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="id">采购批次Id</param>
    /// <param name="remark">备注(可空)</param>
    public UnCheckPurchaseBatchCommand(long id, string? remark)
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
/// 弃审采购批次命令处理器
/// </summary>
[TransientService]
public sealed class UnCheckPurchaseBatchCommandHandler : ICommandHandler<UnCheckPurchaseBatchCommand>
{
    private readonly IPurchaseBatchRepository _repository;
    private readonly IPurchaseBatchDomainService _domainService;

    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="repository">采购批次仓储</param>
    /// <param name="domainService">采购批次领域服务</param>
    public UnCheckPurchaseBatchCommandHandler(IPurchaseBatchRepository repository, IPurchaseBatchDomainService domainService)
    {
        _repository = repository;
        _domainService = domainService;
    }

    /// <inheritdoc />
    [DistributedLock(EntityConst.PurchaseBatch, "command.Id")]
    public async Task HandleAsync(UnCheckPurchaseBatchCommand command, CancellationToken cancellationToken = default)
    {
        PurchaseBatch model = await _domainService.UnCheckAsync(command.Id, command.Remark, cancellationToken);

        await _repository.UpdateAsync(model, autoSave: true, cancellationToken);
    }
}

