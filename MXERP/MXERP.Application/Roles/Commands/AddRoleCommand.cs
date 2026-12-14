using MXERP.Domain.Roles;
using Snow.DependencyInjection;
using Snow.Messaging;

namespace MXERP.Application.Roles.Commands;

/// <summary>
/// 添加角色命令: 返回新角色Id(对应 Java 的 AddRoleCommand)
/// </summary>
/// <remarks>
/// 不 sealed: 修改命令在它基础上多一个 Id, 对应 Java 的 ModifyRoleCommand extends AddRoleCommand。
/// </remarks>
public class AddRoleCommand : ICommand<long>
{
    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="name">角色名称</param>
    /// <param name="remark">备注</param>
    public AddRoleCommand(string name, string? remark)
    {
        Name = name;
        Remark = remark;
    }

    /// <summary>
    /// 角色名称
    /// </summary>
    public string Name { get; private set; }

    /// <summary>
    /// 备注
    /// </summary>
    public string? Remark { get; private set; }
}

/// <summary>
/// 添加角色处理器
/// </summary>
[TransientService]
public sealed class AddRoleCommandHandler : ICommandHandler<AddRoleCommand, long>
{
    private readonly IRoleFactory _factory;
    private readonly IRoleRepository _repository;

    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="factory">角色工厂</param>
    /// <param name="repository">角色仓储</param>
    public AddRoleCommandHandler(IRoleFactory factory, IRoleRepository repository)
    {
        _factory = factory;
        _repository = repository;
    }

    /// <inheritdoc />
    public async Task<long> HandleAsync(AddRoleCommand command, CancellationToken cancellationToken)
    {
        Role role = await _factory.CreateAsync(command.Name, command.Remark, cancellationToken);

        await _repository.InsertAsync(role, autoSave: true, cancellationToken: cancellationToken);

        return role.Id;
    }
}
