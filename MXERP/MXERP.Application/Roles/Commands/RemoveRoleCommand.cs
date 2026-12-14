using MXERP.Application.Abstractions.Locking;
using MXERP.Common.Consts;
using MXERP.Domain.Roles;
using Snow.DependencyInjection;
using Snow.Exceptions;
using Snow.Messaging;

namespace MXERP.Application.Roles.Commands;

/// <summary>
/// 删除角色命令(对应 Java 的 RemoveRoleCommand)
/// </summary>
public sealed class RemoveRoleCommand : ICommand
{
    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="id">角色Id</param>
    public RemoveRoleCommand(long id)
    {
        Id = id;
    }

    /// <summary>
    /// 角色Id
    /// </summary>
    public long Id { get; private set; }
}

/// <summary>
/// 删除角色处理器
/// </summary>
[TransientService]
public sealed class RemoveRoleCommandHandler : ICommandHandler<RemoveRoleCommand>
{
    private readonly IRoleRepository _repository;

    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="repository">角色仓储</param>
    public RemoveRoleCommandHandler(IRoleRepository repository)
    {
        _repository = repository;
    }

    /// <inheritdoc />
    [DistributedLock(EntityConst.Role, "command.Id")]
    public async Task HandleAsync(RemoveRoleCommand command, CancellationToken cancellationToken)
    {
        Role role = await _repository.FindAsync(command.Id, cancellationToken) ?? throw new UserFriendlyException($"角色{command.Id}不存在!");

        role.Delete();

        // 聚合已标删除, 走 UpdateAsync 让软删字段落库
        await _repository.UpdateAsync(role, autoSave: true, cancellationToken: cancellationToken);
    }
}
