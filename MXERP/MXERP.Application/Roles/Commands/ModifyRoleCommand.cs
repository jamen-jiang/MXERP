using MXERP.Application.Abstractions.Locking;
using MXERP.Common.Consts;
using MXERP.Domain.Roles;
using Snow.DependencyInjection;
using Snow.Messaging;

namespace MXERP.Application.Roles.Commands;

/// <summary>
/// 修改角色命令(对应 Java 的 ModifyRoleCommand)
/// </summary>
/// <remarks>继承 <see cref="AddRoleCommand"/>, 只多一个 Id, 与 Java 的 ModifyRoleCommand extends AddRoleCommand 一致。</remarks>
public sealed class ModifyRoleCommand : AddRoleCommand
{
    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="id">角色Id</param>
    /// <param name="name">角色名称</param>
    /// <param name="remark">备注</param>
    public ModifyRoleCommand(long id, string name, string? remark)
        : base(name, remark)
    {
        Id = id;
    }

    /// <summary>
    /// 角色Id
    /// </summary>
    public long Id { get; private set; }
}

/// <summary>
/// 修改角色处理器
/// </summary>
/// <remarks>命令继承自 <see cref="AddRoleCommand"/>, 因此也带返回值, 返回被修改的角色Id。</remarks>
[TransientService]
public sealed class ModifyRoleCommandHandler : ICommandHandler<ModifyRoleCommand, long>
{
    private readonly IRoleDomainService _domainService;
    private readonly IRoleRepository _repository;

    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="domainService">角色领域服务</param>
    /// <param name="repository">角色仓储</param>
    public ModifyRoleCommandHandler(IRoleDomainService domainService, IRoleRepository repository)
    {
        _domainService = domainService;
        _repository = repository;
    }

    /// <inheritdoc />
    [DistributedLock(EntityConst.Role, "command.Id")]
    public async Task<long> HandleAsync(ModifyRoleCommand command, CancellationToken cancellationToken)
    {
        Role role = await _domainService.ModifyAsync(command.Id, command.Name, command.Remark, cancellationToken);

        await _repository.UpdateAsync(role, autoSave: true, cancellationToken: cancellationToken);

        return role.Id;
    }
}
