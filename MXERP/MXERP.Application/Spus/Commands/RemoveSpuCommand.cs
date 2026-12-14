using MXERP.Application.Abstractions.Locking;
using MXERP.Common.Consts;
using MXERP.Domain.Spus;
using Snow.DependencyInjection;
using Snow.Exceptions;
using Snow.Messaging;

namespace MXERP.Application.Spus.Commands;

/// <summary>
/// 删除产品命令
/// </summary>
public sealed class RemoveSpuCommand : ICommand
{
    /// <summary>
    /// 供模型绑定使用的无参构造器
    /// </summary>
    public RemoveSpuCommand()
    {
    }

    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="id">产品Id</param>
    public RemoveSpuCommand(long id)
    {
        Id = id;
    }

    /// <summary>
    /// 产品Id
    /// </summary>
    public long Id { get; set; }
}

/// <summary>
/// 删除产品命令处理器
/// </summary>
[TransientService]
public sealed class RemoveSpuCommandHandler : ICommandHandler<RemoveSpuCommand>
{
    private readonly ISpuRepository _repository;

    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="repository">产品仓储</param>
    public RemoveSpuCommandHandler(ISpuRepository repository)
    {
        _repository = repository;
    }

    /// <inheritdoc />
    [DistributedLock(EntityConst.Spu, "command.Id")]
    public async Task HandleAsync(RemoveSpuCommand command, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(command);

        Spu? model = await _repository.FindAsync(command.Id, cancellationToken: cancellationToken);
        if (model is null)
        {
            throw new UserFriendlyException($"产品{command.Id}不存在!");
        }

        model.Delete();
        await _repository.UpdateAsync(model, autoSave: true, cancellationToken);
    }
}
