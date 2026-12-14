using MXERP.Domain.Dictionaries;
using MXERP.Application.Abstractions.Locking;
using MXERP.Common.Consts;
using Snow.DependencyInjection;
using Snow.Exceptions;
using Snow.Messaging;

namespace MXERP.Application.Dictionaries.Commands;

/// <summary>
/// 删除字典命令(对应 Java 的 RemoveDictionaryCommand)
/// </summary>
public sealed class RemoveDictionaryCommand : ICommand
{
    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="id">字典Id</param>
    public RemoveDictionaryCommand(long id)
    {
        Id = id;
    }

    /// <summary>
    /// 字典Id
    /// </summary>
    public long Id { get; private set; }
}

/// <summary>
/// 删除字典处理器
/// </summary>
[TransientService]
public sealed class RemoveDictionaryCommandHandler : ICommandHandler<RemoveDictionaryCommand>
{
    private readonly IDictionaryRepository _repository;

    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="repository">字典仓储</param>
    public RemoveDictionaryCommandHandler(IDictionaryRepository repository)
    {
        _repository = repository;
    }

    /// <inheritdoc />
    [DistributedLock(EntityConst.Dictionary, "command.Id")]
    public async Task HandleAsync(RemoveDictionaryCommand command, CancellationToken cancellationToken)
    {
        Dictionary model = await _repository.FindAsync(command.Id, cancellationToken: cancellationToken)
            ?? throw new UserFriendlyException($"字典{command.Id}不存在!");

        // 软删除: DeleteAsync 只 Set<T>().Remove(entity), 不触发领域对象的 Delete(), 因此走 Update
        model.Delete();
        await _repository.UpdateAsync(model, autoSave: true, cancellationToken: cancellationToken);
    }
}
