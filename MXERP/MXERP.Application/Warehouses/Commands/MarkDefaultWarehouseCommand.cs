using MXERP.Application.Abstractions.Locking;
using MXERP.Common.Consts;
using MXERP.Domain.Warehouses;
using Snow.DependencyInjection;
using Snow.Messaging;

namespace MXERP.Application.Warehouses.Commands;

/// <summary>
/// 标记默认仓库命令(对应 Java MarkDefaultWarehouseCommand)
/// </summary>
public sealed class MarkDefaultWarehouseCommand : ICommand
{
    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="id">仓库Id</param>
    public MarkDefaultWarehouseCommand(long id)
    {
        Id = id;
    }

    /// <summary>
    /// 仓库Id
    /// </summary>
    public long Id { get; private set; }
}

/// <summary>
/// 标记默认仓库命令处理器
/// <para>领域服务已经清掉旧默认并标记新默认, 这里只负责把两个聚合都落库。</para>
/// </summary>
[TransientService]
public sealed class MarkDefaultWarehouseCommandHandler : ICommandHandler<MarkDefaultWarehouseCommand>
{
    private readonly IWarehouseDomainService _domainService;
    private readonly IWarehouseRepository _repository;

    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="domainService">仓库领域服务</param>
    /// <param name="repository">仓库仓储</param>
    public MarkDefaultWarehouseCommandHandler(IWarehouseDomainService domainService, IWarehouseRepository repository)
    {
        _domainService = domainService;
        _repository = repository;
    }

    /// <inheritdoc />
    [DistributedLock(EntityConst.Warehouse, "command.Id")]
    public async Task HandleAsync(MarkDefaultWarehouseCommand command, CancellationToken cancellationToken)
    {
        MXERP.Domain.Warehouses.MarkDefaultResult result = await _domainService.MarkDefaultAsync(command.Id, cancellationToken);

        if (result.OldDefault is not null)
        {
            await _repository.UpdateAsync(result.OldDefault, autoSave: true, cancellationToken);
        }

        await _repository.UpdateAsync(result.NewDefault, autoSave: true, cancellationToken);
    }
}
