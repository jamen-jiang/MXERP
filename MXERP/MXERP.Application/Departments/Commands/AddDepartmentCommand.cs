using MXERP.Domain.Departments;
using Snow.DependencyInjection;
using Snow.Messaging;

namespace MXERP.Application.Departments.Commands;

/// <summary>
/// 添加部门命令: 返回新部门Id(对应 Java 的 AddDepartmentCommand)
/// </summary>
/// <remarks>
/// 不 sealed: 修改命令在它基础上多一个 Id, 对应 Java 的 ModifyDepartmentCommand extends AddDepartmentCommand。
/// </remarks>
public class AddDepartmentCommand : ICommand<long>
{
    /// <summary>
    /// 构造器
    /// </summary>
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
    public AddDepartmentCommand(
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
    {
        CompanyId = companyId;
        ParentId = parentId;
        Code = code;
        Name = name;
        NumberCode = numberCode;
        Telephone = telephone;
        Fax = fax;
        Email = email;
        Sort = sort;
        Address = address;
        Remark = remark;
    }

    /// <summary>
    /// 公司Id
    /// </summary>
    public long CompanyId { get; private set; }

    /// <summary>
    /// 父Id(可空)
    /// </summary>
    public long? ParentId { get; private set; }

    /// <summary>
    /// 组织机构代码
    /// </summary>
    public string Code { get; private set; }

    /// <summary>
    /// 组织机构名称
    /// </summary>
    public string Name { get; private set; }

    /// <summary>
    /// 数字代码(可空)
    /// </summary>
    public string? NumberCode { get; private set; }

    /// <summary>
    /// 电话号码(可空)
    /// </summary>
    public string? Telephone { get; private set; }

    /// <summary>
    /// 传真(可空)
    /// </summary>
    public string? Fax { get; private set; }

    /// <summary>
    /// 邮箱(可空)
    /// </summary>
    public string? Email { get; private set; }

    /// <summary>
    /// 排序(可空)
    /// </summary>
    public int? Sort { get; private set; }

    /// <summary>
    /// 地址(可空)
    /// </summary>
    public string? Address { get; private set; }

    /// <summary>
    /// 备注(可空)
    /// </summary>
    public string? Remark { get; private set; }
}

/// <summary>
/// 添加部门处理器
/// <para>对应 Java AddDepartmentCommandHandler: 领域服务算层级并返回主部门 + 需要同步层级的子部门, 这里逐个落库。</para>
/// </summary>
[TransientService]
public sealed class AddDepartmentCommandHandler : ICommandHandler<AddDepartmentCommand, long>
{
    private readonly IDepartmentDomainService _domainService;
    private readonly IDepartmentRepository _repository;

    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="domainService">部门领域服务</param>
    /// <param name="repository">部门仓储</param>
    public AddDepartmentCommandHandler(IDepartmentDomainService domainService, IDepartmentRepository repository)
    {
        _domainService = domainService;
        _repository = repository;
    }

    /// <inheritdoc />
    public async Task<long> HandleAsync(AddDepartmentCommand command, CancellationToken cancellationToken)
    {
        // 1. 通过领域服务创建部门(内部算 level + 递归子部门)
        DepartmentGenerateResult result = await _domainService.CreateAsync(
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

        // 2. 保存主部门
        await _repository.InsertAsync(result.Department, autoSave: true, cancellationToken: cancellationToken);

        // 3. 保存所有子部门(level 被更新)
        foreach (Department child in result.Departments)
        {
            await _repository.InsertAsync(child, autoSave: true, cancellationToken: cancellationToken);
        }

        return result.Department.Id;
    }
}
