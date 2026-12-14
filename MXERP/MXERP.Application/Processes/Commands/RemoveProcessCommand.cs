using MXERP.Application.Abstractions.Locking;
using MXERP.Common.Consts;
using MXERP.Domain.Processes;
using Snow.DependencyInjection;
using Snow.Exceptions;
using Snow.Messaging;

namespace MXERP.Application.Processes.Commands;

/// <summary>
/// 删除工序命令(对应 Java RemoveProcessCommand)
/// </summary>
public sealed class RemoveProcessCommand : ICommand
{
    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="id">工序Id</param>
    public RemoveProcessCommand(long id)
    {
        Id = id;
    }

    /// <summary>
    /// 工序Id
    /// </summary>
    public long Id { get; private set; }
}

/// <summary>
/// 删除工序命令处理器
/// </summary>
[TransientService]
public sealed class RemoveProcessCommandHandler : ICommandHandler<RemoveProcessCommand>
{
    private readonly IProcessRepository _repository;

    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="repository">工序仓储</param>
    public RemoveProcessCommandHandler(IProcessRepository repository)
    {
        _repository = repository;
    }

    /// <inheritdoc />
    [DistributedLock(EntityConst.Process, "command.Id")]
    public async Task HandleAsync(RemoveProcessCommand command, CancellationToken cancellationToken)
    {
        Process process = await _repository.FindAsync(command.Id, cancellationToken)
            ?? throw new UserFriendlyException($"工序{command.Id}不存在!");

        process.Delete();

        await _repository.UpdateAsync(process, autoSave: true, cancellationToken);
    }
}
