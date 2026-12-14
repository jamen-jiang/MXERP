using MXERP.Application.Abstractions.Locking;
using MXERP.Common.Consts;
using MXERP.Domain.SerialNumbers;
using Snow.DependencyInjection;
using Snow.Exceptions;
using Snow.Messaging;

namespace MXERP.Application.SerialNumbers.Commands;

/// <summary>
/// 删除流水号命令(对应 Java 的 RemoveSerialNumberCommand)
/// </summary>
public sealed class RemoveSerialNumberCommand : ICommand
{
    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="id">流水号Id</param>
    public RemoveSerialNumberCommand(long id)
    {
        Id = id;
    }

    /// <summary>
    /// 流水号Id
    /// </summary>
    public long Id { get; private set; }
}

/// <summary>
/// 删除流水号处理器
/// </summary>
[TransientService]
public sealed class RemoveSerialNumberCommandHandler : ICommandHandler<RemoveSerialNumberCommand>
{
    private readonly ISerialNumberRepository _repository;

    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="repository">流水号仓储</param>
    public RemoveSerialNumberCommandHandler(ISerialNumberRepository repository)
    {
        _repository = repository;
    }

    /// <inheritdoc />
    [DistributedLock(EntityConst.SerialNumber, "command.Id")]
    public async Task HandleAsync(RemoveSerialNumberCommand command, CancellationToken cancellationToken)
    {
        SerialNumber model = await _repository.FindAsync(command.Id, cancellationToken)
            ?? throw new UserFriendlyException($"流水号{command.Id}不存在!");

        model.Delete();

        // 聚合自己已经标记删除, 这里只能走更新把删除状态落库
        await _repository.UpdateAsync(model, autoSave: true, cancellationToken: cancellationToken);
    }
}

