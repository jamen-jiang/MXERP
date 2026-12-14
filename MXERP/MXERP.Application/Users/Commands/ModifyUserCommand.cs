using MXERP.Application.Abstractions.Locking;
using MXERP.Common.Consts;
using MXERP.Domain.Users;
using Snow.DependencyInjection;
using Snow.Messaging;

namespace MXERP.Application.Users.Commands;

/// <summary>
/// 修改用户命令(对应 Java 的 ModifyUserCommand)
/// </summary>
public sealed class ModifyUserCommand : AddUserCommand
{
    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="id">用户Id</param>
    /// <param name="name">用户名称</param>
    /// <param name="userName">账号</param>
    /// <param name="email">邮箱(可空)</param>
    /// <param name="password">密码</param>
    /// <param name="remark">备注(可空)</param>
    /// <param name="postIds">岗位Id列表</param>
    /// <param name="roleIds">角色Id列表(可空)</param>
    public ModifyUserCommand(long id, string name, string userName, string? email, string password, string? remark, List<long> postIds, List<long>? roleIds)
        : base(name, userName, email, password, remark, postIds, roleIds)
    {
        Id = id;
    }

    /// <summary>
    /// 用户Id
    /// </summary>
    public long Id { get; private set; }
}

/// <summary>
/// 修改用户处理器
/// </summary>
[TransientService]
public sealed class ModifyUserCommandHandler : ICommandHandler<ModifyUserCommand, long>
{
    private readonly IUserDomainService _domainService;
    private readonly IUserRepository _repository;

    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="domainService">用户领域服务</param>
    /// <param name="repository">用户仓储</param>
    public ModifyUserCommandHandler(IUserDomainService domainService, IUserRepository repository)
    {
        _domainService = domainService;
        _repository = repository;
    }

    /// <inheritdoc />
    [DistributedLock(EntityConst.User, "command.Id")]
    public async Task<long> HandleAsync(ModifyUserCommand command, CancellationToken cancellationToken)
    {
        User user = await _domainService.ModifyAsync(command.Id, command.Name, command.UserName, command.Email, command.Password, command.Remark, command.PostIds, command.RoleIds, cancellationToken);

        await _repository.UpdateAsync(user, autoSave: true, cancellationToken: cancellationToken);

        return user.Id;
    }
}
