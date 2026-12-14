using MXERP.Domain.Departments;
using MXERP.Application.Abstractions.Locking;
using MXERP.Common.Consts;
using Snow.DependencyInjection;
using Snow.Messaging;

namespace MXERP.Application.Departments.Commands;

/// <summary>
/// 修改部门命令: 对应 Java 的 ModifyDepartmentCommand extends AddDepartmentCommand, 只多一个 Id
/// </summary>
public sealed class ModifyDepartmentCommand : AddDepartmentCommand
{
    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="id">部门Id</param>
    /// <param name="companyId">公司Id</param>
    /// <param name="parentId">父Id(可空)</param>
    /// <param name="code">组织机构代码</param>
    /// <param name="name">组织机构名称</param>
    /// <param name="numberCode">数字代码(可空)</param>
    /// <param name="telephone">电话号码(可空)</param>
    /// <param name="fax">传真(可空)</param>
    /// <param name="email">邮箱(可空)</param>
    /// <param name="sort">排序(可空)</param>
    /// <param name="address">地址(可空)</param>
    /// <param name="remark">备注(可空)</param>
    public ModifyDepartmentCommand(
        long id,
        long companyId,
        long? parentId,
        string code,
        string name,
        string? numberCode,
        string? telephone,
        string? fax,
        string? email,
        int? sort,
        string? address,
        string? remark)
        : base(companyId, parentId, code, name, numberCode, telephone, fax, email, sort, address, remark)
    {
        Id = id;
    }

    /// <summary>
    /// 部门Id
    /// </summary>
    public long Id { get; private set; }
}

/// <summary>
/// 修改部门处理器
/// </summary>
[TransientService]
public sealed class ModifyDepartmentCommandHandler : ICommandHandler<ModifyDepartmentCommand, long>
{
    private readonly IDepartmentDomainService _domainService;
    private readonly IDepartmentRepository _repository;

    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="domainService">部门领域服务</param>
    /// <param name="repository">部门仓储</param>
    public ModifyDepartmentCommandHandler(IDepartmentDomainService domainService, IDepartmentRepository repository)
    {
        _domainService = domainService;
        _repository = repository;
    }

    /// <inheritdoc />
    [DistributedLock(EntityConst.Department, "command.Id")]
    public async Task<long> HandleAsync(ModifyDepartmentCommand command, CancellationToken cancellationToken)
    {
        DepartmentGenerateResult result = await _domainService.ModifyAsync(
            command.Id,
            command.CompanyId,
            command.ParentId,
            command.Code,
            command.Name,
            command.NumberCode,
            command.Telephone,
            command.Fax,
            command.Email,
            command.Sort,
            command.Address,
            command.Remark,
            cancellationToken
        );

        await _repository.UpdateAsync(result.Department, autoSave: true, cancellationToken: cancellationToken);

        // 子部门只是 level 变了, 走 Update(领域对象已经改过属性, 不能再用 Insert)
        foreach (Department child in result.Departments)
        {
            await _repository.UpdateAsync(child, autoSave: true, cancellationToken: cancellationToken);
        }

        return result.Department.Id;
    }
}
