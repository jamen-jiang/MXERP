using MXERP.Application.Abstractions.Locking;
using MXERP.Common.Consts;
using MXERP.Domain.CustomerGroups;
using Snow.DependencyInjection;
using Snow.Exceptions;
using Snow.Messaging;

namespace MXERP.Application.CustomerGroups.Commands;

/// <summary>
/// 修改客户分组命令
/// </summary>
/// <remarks>继承 <see cref="AddCustomerGroupCommand"/>, 只多一个 Id。</remarks>
public sealed class ModifyCustomerGroupCommand : AddCustomerGroupCommand
{
    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="id">客户分组Id</param>
    /// <param name="type">类型(可空)</param>
    /// <param name="code">客户分组代码</param>
    /// <param name="name">客户分组名称</param>
    /// <param name="currencyId">币种Id</param>
    /// <param name="payMode">付款方式(可空)</param>
    /// <param name="address">地址(可空)</param>
    /// <param name="remark">备注</param>
    public ModifyCustomerGroupCommand(long id, string? type, string code, string name, long currencyId, string? payMode, string? address, string? remark)
        : base(type, code, name, currencyId, payMode, address, remark)
    {
        Id = id;
    }

    /// <summary>
    /// 客户分组Id
    /// </summary>
    public long Id { get; private set; }
}

/// <summary>
/// 修改客户分组处理器
/// </summary>
[TransientService]
public sealed class ModifyCustomerGroupCommandHandler : ICommandHandler<ModifyCustomerGroupCommand, long>
{
    private readonly ICustomerGroupRepository _repository;
    private readonly CustomerGroupDomainService _domainService;

    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="repository">客户分组仓储</param>
    /// <param name="domainService">客户分组领域服务</param>
    public ModifyCustomerGroupCommandHandler(ICustomerGroupRepository repository, CustomerGroupDomainService domainService)
    {
        _repository = repository;
        _domainService = domainService;
    }

    /// <inheritdoc />
    [DistributedLock(EntityConst.CustomerGroup, "command.Id")]
    public async Task<long> HandleAsync(ModifyCustomerGroupCommand command, CancellationToken cancellationToken)
    {
        CustomerGroup customerGroup = await _domainService.ModifyAsync(command.Id, command.Type, command.Code, command.Name, command.CurrencyId, command.PayMode, command.Address, command.Remark, cancellationToken);
        await _repository.UpdateAsync(customerGroup, autoSave: true, cancellationToken: cancellationToken);

        return customerGroup.Id;
    }
}
