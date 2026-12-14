using MXERP.Domain.Diameters;
using MXERP.Application.Abstractions.Locking;
using MXERP.Common.Consts;
using Snow.DependencyInjection;
using Snow.Exceptions;
using Snow.Messaging;

namespace MXERP.Application.Diameters.Commands;

/// <summary>
/// 删除直径命令(对应 Java 的 RemoveDiameterCommand)
/// </summary>
public sealed class RemoveDiameterCommand : ICommand
{
    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="id">直径Id</param>
    public RemoveDiameterCommand(long id)
    {
        Id = id;
    }

    /// <summary>
    /// 直径Id
    /// </summary>
    public long Id { get; private set; }
}

/// <summary>
/// 删除直径处理器
/// </summary>
[TransientService]
public sealed class RemoveDiameterCommandHandler : ICommandHandler<RemoveDiameterCommand>
{
    private readonly IDiameterRepository _repository;

    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="repository">直径仓储</param>
    public RemoveDiameterCommandHandler(IDiameterRepository repository)
    {
        _repository = repository;
    }

    /// <inheritdoc />
    [DistributedLock(EntityConst.Diameter, "command.Id")]
    public async Task HandleAsync(RemoveDiameterCommand command, CancellationToken cancellationToken)
    {
        Diameter diameter = await _repository.FindAsync(command.Id, cancellationToken: cancellationToken)
            ?? throw new UserFriendlyException($"直径{command.Id}不存在!");

        // 先走领域对象的 Delete(): 它自己挡默认直径(IsDefault 时抛异常);
        // 仓储的 DeleteAsync 只是把实体标记为 Deleted, 不会触发这条领域校验。
        diameter.Delete();

        await _repository.UpdateAsync(diameter, autoSave: true, cancellationToken: cancellationToken);
    }
}
