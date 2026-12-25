using MXERP.Domain.SpecAttributes;
using SpecAttributeEntity = MXERP.Domain.SpecAttributes.SpecAttribute;
using MXERP.Application.Abstractions.Locking;
using MXERP.Common.Consts;
using Snow.DependencyInjection;
using Snow.Exceptions;
using Snow.Messaging;

namespace MXERP.Application.SpecAttributes.Commands;

/// <summary>
/// 删除属性命令(对应 Java 的 RemoveSpecAttributeCommand)
/// </summary>
public sealed class RemoveSpecAttributeCommand : ICommand
{
    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="id">属性Id</param>
    public RemoveSpecAttributeCommand(long id)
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
public sealed class RemoveSpecAttributeCommandHandler : ICommandHandler<RemoveSpecAttributeCommand>
{
    private readonly ISpecAttributeRepository _repository;

    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="repository">属性仓储</param>
    public RemoveSpecAttributeCommandHandler(ISpecAttributeRepository repository)
    {
        _repository = repository;
    }

    /// <inheritdoc />
    [DistributedLock(EntityConst.SpecAttribute, "command.Id")]
    public async Task HandleAsync(RemoveSpecAttributeCommand command, CancellationToken cancellationToken = default)
    {
        SpecAttributeEntity model = await _repository.FindAsync(command.Id, cancellationToken: cancellationToken)
            ?? throw new UserFriendlyException($"属性{command.Id}不存在!");

        // 软删除: DeleteAsync 只 DbSet.Remove, 不触发领域对象的 Delete(), 所以走 Update
        model.Delete();
        await _repository.UpdateAsync(model, autoSave: true, cancellationToken: cancellationToken);
    }
}
