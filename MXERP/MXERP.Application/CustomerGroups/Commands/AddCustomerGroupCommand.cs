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
    /// <param name="type">类型(可空)</param>
    /// <param name="code">客户分组代码</param>
    /// <param name="name">客户分组名称</param>
    /// <param name="currencyId">币种Id</param>
    /// <param name="payMode">付款方式(可空)</param>
    /// <param name="address">地址(可空)</param>
    /// <param name="remark">备注</param>
    public AddCustomerGroupCommand(string? type, string code, string name, long currencyId, string? payMode, string? address, string? remark)
    {
        Type = type;
        Code = code;
        Name = name;
        CurrencyId = currencyId;
        PayMode = payMode;
        Address = address;
        Remark = remark;
    }

    /// <summary>
    /// 类型(可空)
    /// </summary>
    public string? Type { get; private set; }

    /// <summary>
    /// 客户分组代码
    /// </summary>
    public string Code { get; private set; }

    /// <summary>
    /// 客户分组名称
    /// </summary>
    public string Name { get; private set; }

    /// <summary>
    /// 币种Id
    /// </summary>
    public long CurrencyId { get; private set; }

    /// <summary>
    /// 付款方式(可空)
    /// </summary>
    public string? PayMode { get; private set; }

    /// <summary>
    /// 地址(可空)
    /// </summary>
    public string? Address { get; private set; }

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
    private readonly CustomerGroupDomainService _domainService;
    private readonly ICustomerGroupRepository _repository;

    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="domainService">客户分组领域服务</param>
    /// <param name="repository">客户分组仓储</param>
    public AddCustomerGroupCommandHandler(CustomerGroupDomainService domainService, ICustomerGroupRepository repository)
    {
        _domainService = domainService;
        _repository = repository;
    }

    /// <inheritdoc />
    public async Task<long> HandleAsync(AddCustomerGroupCommand command, CancellationToken cancellationToken)
    {
        CustomerGroup customerGroup = await _domainService.CreateAsync(command.Type, command.Code, command.Name, command.CurrencyId, command.PayMode, command.Address, command.Remark, cancellationToken);
        await _repository.InsertAsync(customerGroup, autoSave: true, cancellationToken: cancellationToken);

        return customerGroup.Id;
    }
}
