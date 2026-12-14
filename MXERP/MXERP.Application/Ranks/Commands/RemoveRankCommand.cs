using MXERP.Application.Abstractions.Locking;
using MXERP.Common.Consts;
using MXERP.Domain.Ranks;
using Snow.DependencyInjection;
using Snow.Messaging;

namespace MXERP.Application.Ranks.Commands;

/// <summary>
/// 删除职级命令(对应 Java 的 RemoveRankCommand)
/// </summary>
public sealed class RemoveRankCommand : ICommand
{
    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="id">职级Id</param>
    public RemoveRankCommand(long id)
    {
        Id = id;
    }

    /// <summary>
    /// 职级Id
    /// </summary>
    public long Id { get; private set; }
}

/// <summary>
/// 删除职级处理器
/// </summary>
/// <remarks>
/// 领域服务把自身与所有子孙职级都标了删除, 这里逐个 UpdateAsync(不能 DeleteAsync, 否则软删标记丢失)。
/// </remarks>
[TransientService]
public sealed class RemoveRankCommandHandler : ICommandHandler<RemoveRankCommand>
{
    private readonly IRankDomainService _domainService;
    private readonly IRankRepository _repository;

    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="domainService">职级领域服务</param>
    /// <param name="repository">职级仓储</param>
    public RemoveRankCommandHandler(IRankDomainService domainService, IRankRepository repository)
    {
        _domainService = domainService;
        _repository = repository;
    }

    /// <inheritdoc />
    [DistributedLock(EntityConst.Rank, "command.Id")]
    public async Task HandleAsync(RemoveRankCommand command, CancellationToken cancellationToken)
    {
        List<Rank> list = await _domainService.RemoveWithChildrenAsync(command.Id, cancellationToken);

        foreach (Rank rank in list)
        {
            await _repository.UpdateAsync(rank, autoSave: true, cancellationToken: cancellationToken);
        }
    }
}
