using MXERP.Domain.CustomerGroups;
using Snow.DependencyInjection;
using Snow.Messaging;

namespace MXERP.Application.CustomerGroups.Commands;

/// <summary>
/// 添加客户分组命令: 返回新客户分组Id
/// </summary>
/// <remarks>
/// 不 sealed: 修改命令在它基础上多一个 Id。
/// </remarks>
public class AddCustomerGroupCommand : ICommand<long>
{
    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="code">客户分组代码</param>
    /// <param name="name">客户分组名称</param>
    /// <param name="remark">备注</param>
    public AddCustomerGroupCommand(string code, string name, string? remark)
    {
        Code = code;
        Name = name;
        Remark = remark;
    }

    /// <summary>
    /// 客户分组代码
    /// </summary>
    public string Code { get; private set; }

    /// <summary>
    /// 客户分组名称
    /// </summary>
    public string Name { get; private set; }

    /// <summary>
    /// 备注
    /// </summary>
    public string? Remark { get; private set; }
}

/// <summary>
/// 添加客户分组处理器
/// </summary>
[TransientService]
public sealed class AddCustomerGroupCommandHandler : ICommandHandler<AddCustomerGroupCommand, long>
{
    private readonly CustomerGroupFactory _factory;
    private readonly ICustomerGroupRepository _repository;

    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="factory">客户分组工厂</param>
    /// <param name="repository">客户分组仓储</param>
    public AddCustomerGroupCommandHandler(CustomerGroupFactory factory, ICustomerGroupRepository repository)
    {
        _factory = factory;
        _repository = repository;
    }

    /// <inheritdoc />
    public async Task<long> HandleAsync(AddCustomerGroupCommand command, CancellationToken cancellationToken)
    {
        CustomerGroup customerGroup = await _factory.CreateAsync(command.Code, command.Name, command.Remark, cancellationToken);
        await _repository.InsertAsync(customerGroup, autoSave: true, cancellationToken: cancellationToken);

        return customerGroup.Id;
    }
}
