using MXERP.Application.Abstractions.Locking;
using MXERP.Common.Consts;
using MXERP.Domain.Spus;
using Snow.DependencyInjection;
using Snow.Exceptions;
using Snow.Messaging;

namespace MXERP.Application.Spus.Commands;

/// <summary>
/// 恢复订购产品命令
/// </summary>
public sealed class EnableSpuCommand : ICommand
{
    /// <summary>
    /// 供模型绑定使用的无参构造器
    /// </summary>
    public EnableSpuCommand()
    {
    }

    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="id">产品Id</param>
    public EnableSpuCommand(long id)
    {
        Id = id;
    }

    /// <summary>
    /// 产品Id
    /// </summary>
    public long Id { get; set; }
}

/// <summary>
/// 恢复订购产品命令处理器
/// </summary>
[TransientService]
public sealed class EnableSpuCommandHandler : ICommandHandler<EnableSpuCommand>
{
    private readonly ISpuRepository _repository;

    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="repository">产品仓储</param>
    public EnableSpuCommandHandler(ISpuRepository repository)
    {
        _repository = repository;
    }

    /// <inheritdoc />
    [DistributedLock(EntityConst.Spu, "command.Id")]
    public async Task HandleAsync(EnableSpuCommand command, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(command);

        Spu? model = await _repository.FindAsync(command.Id, cancellationToken: cancellationToken);
        if (model is null)
        {
            throw new UserFriendlyException($"产品{command.Id}不存在!");
        }

        model.Enable();
        await _repository.UpdateAsync(model, autoSave: true, cancellationToken);
    }
}
