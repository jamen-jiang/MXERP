using MXERP.Domain.Users;
using Snow.DependencyInjection;
using Snow.Messaging;

namespace MXERP.Application.Users.Commands;

/// <summary>
/// 添加用户命令: 返回新用户Id(对应 Java 的 AddUserCommand)
/// </summary>
/// <remarks>
/// 不 sealed: 修改命令在它基础上多一个 Id, 对应 Java 的 ModifyUserCommand extends AddUserCommand。
/// </remarks>
public class AddUserCommand : ICommand<long>
{
    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="name">用户名称</param>
    /// <param name="userName">账号</param>
    /// <param name="email">邮箱(可空)</param>
    /// <param name="password">密码</param>
    /// <param name="remark">备注(可空)</param>
    /// <param name="postIds">岗位Id列表</param>
    /// <param name="roleIds">角色Id列表(可空)</param>
    public AddUserCommand(string name, string userName, string? email, string password, string? remark, List<long> postIds, List<long>? roleIds)
    {
        Name = name;
        UserName = userName;
        Email = email;
        Password = password;
        Remark = remark;
        PostIds = postIds ?? [];
        RoleIds = roleIds;
    }

    /// <summary>
    /// 用户名称
    /// </summary>
    public string Name { get; private set; }

    /// <summary>
    /// 账号
    /// </summary>
    public string UserName { get; private set; }

    /// <summary>
    /// 邮箱(可空)
    /// </summary>
    public string? Email { get; private set; }

    /// <summary>
    /// 密码
    /// </summary>
    public string Password { get; private set; }

    /// <summary>
    /// 备注(可空)
    /// </summary>
    public string? Remark { get; private set; }

    /// <summary>
    /// 岗位Id列表
    /// </summary>
    public List<long> PostIds { get; private set; }

    /// <summary>
    /// 角色Id列表(可空)
    /// </summary>
    public List<long>? RoleIds { get; private set; }
}

/// <summary>
/// 添加用户处理器
/// </summary>
[TransientService]
public sealed class AddUserCommandHandler : ICommandHandler<AddUserCommand, long>
{
    private readonly IUserFactory _factory;
    private readonly IUserRepository _repository;

    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="factory">用户工厂</param>
    /// <param name="repository">用户仓储</param>
    public AddUserCommandHandler(IUserFactory factory, IUserRepository repository)
    {
        _factory = factory;
        _repository = repository;
    }

    /// <inheritdoc />
    public async Task<long> HandleAsync(AddUserCommand command, CancellationToken cancellationToken)
    {
        // 工厂里已做名称/账号/邮箱唯一校验
        User user = await _factory.CreateAsync(command.Name, command.UserName, command.Email, command.Password, command.Remark, command.PostIds, command.RoleIds, cancellationToken);

        await _repository.InsertAsync(user, autoSave: true, cancellationToken: cancellationToken);

        return user.Id;
    }
}
