using MXERP.Domain.Attributes;
using AttributeEntity = MXERP.Domain.Attributes.Attribute;
using MXERP.Application.Abstractions.Locking;
using MXERP.Common.Consts;
using Snow.DependencyInjection;
using Snow.Exceptions;
using Snow.Messaging;

namespace MXERP.Application.Attributes.Commands;

/// <summary>
/// 删除属性命令(对应 Java 的 RemoveAttributeCommand)
/// </summary>
public sealed class RemoveAttributeCommand : ICommand
{
    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="id">属性Id</param>
    public RemoveAttributeCommand(long id)
    {
        Id = id;
    }

    /// <summary>
    /// 属性Id
    /// </summary>
    public long Id { get; }
}

/// <summary>
/// 删除属性命令处理器
/// </summary>
[TransientService]
public sealed class RemoveAttributeCommandHandler : ICommandHandler<RemoveAttributeCommand>
{
    private readonly IAttributeRepository _repository;

    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="repository">属性仓储</param>
    public RemoveAttributeCommandHandler(IAttributeRepository repository)
    {
        _repository = repository;
    }

    /// <inheritdoc />
    [DistributedLock(EntityConst.Attribute, "command.Id")]
    public async Task HandleAsync(RemoveAttributeCommand command, CancellationToken cancellationToken = default)
    {
        AttributeEntity model = await _repository.FindAsync(command.Id, cancellationToken: cancellationToken)
            ?? throw new UserFriendlyException($"属性{command.Id}不存在!");

        // 软删除: DeleteAsync 只 DbSet.Remove, 不触发领域对象的 Delete(), 所以走 Update
        model.Delete();
        await _repository.UpdateAsync(model, autoSave: true, cancellationToken: cancellationToken);
    }
}
