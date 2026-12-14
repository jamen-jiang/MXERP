using MXERP.Domain.Departments;
using MXERP.Domain.Employees;
using Snow.DependencyInjection;
using Snow.Exceptions;
using Snow.Messaging;

namespace MXERP.Application.Employees.Commands;

/// <summary>
/// 导入员工命令(对应 Java ImportEmployeeCommand)
/// <para>与添加命令的差别: 部门用编码定位, 性别是字符串("女"为 true)。</para>
/// </summary>
public sealed class ImportEmployeeCommand : ICommand
{
    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="number">员工号</param>
    /// <param name="barCode">员工条码</param>
    /// <param name="name">员工姓名</param>
    /// <param name="departmentCode">部门编码</param>
    /// <param name="gender">性别字符串(可空, "女"为 true)</param>
    /// <param name="isEnable">是否启用, 缺省 false</param>
    /// <param name="remark">备注(可空)</param>
    public ImportEmployeeCommand(string number, string barCode, string name, string departmentCode, string? gender, bool? isEnable, string? remark)
    {
        Number = number;
        BarCode = barCode;
        Name = name;
        DepartmentCode = departmentCode;
        Gender = gender;
        IsEnable = isEnable ?? false;
        Remark = remark;
    }

    /// <summary>
    /// 员工号
    /// </summary>
    public string Number { get; private set; }

    /// <summary>
    /// 员工条码
    /// </summary>
    public string BarCode { get; private set; }

    /// <summary>
    /// 员工姓名
    /// </summary>
    public string Name { get; private set; }

    /// <summary>
    /// 部门编码
    /// </summary>
    public string DepartmentCode { get; private set; }

    /// <summary>
    /// 性别字符串(可空)
    /// </summary>
    public string? Gender { get; private set; }

    /// <summary>
    /// 是否启用
    /// </summary>
    public bool IsEnable { get; private set; }

    /// <summary>
    /// 备注(可空)
    /// </summary>
    public string? Remark { get; private set; }
}

/// <summary>
/// 导入员工命令处理器
/// </summary>
[TransientService]
public sealed class ImportEmployeeCommandHandler : ICommandHandler<ImportEmployeeCommand>
{
    private readonly IEmployeeDomainService _domainService;
    private readonly IEmployeeRepository _repository;
    private readonly IDepartmentRepository _departmentRepository;

    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="domainService">员工领域服务</param>
    /// <param name="repository">员工仓储</param>
    /// <param name="departmentRepository">部门仓储</param>
    public ImportEmployeeCommandHandler(IEmployeeDomainService domainService, IEmployeeRepository repository, IDepartmentRepository departmentRepository)
    {
        _domainService = domainService;
        _repository = repository;
        _departmentRepository = departmentRepository;
    }

    /// <inheritdoc />
    public async Task HandleAsync(ImportEmployeeCommand command, CancellationToken cancellationToken)
    {
        Department department = await _departmentRepository.GetByCodeAsync(command.DepartmentCode, cancellationToken)
            ?? throw new UserFriendlyException($"部门{command.DepartmentCode}不存在!");

        Employee employee = await _domainService.ImportGenerateAsync(
            command.Number,
            command.BarCode,
            command.Name,
            department.Id,
            command.Gender,
            command.IsEnable,
            command.Remark,
            cancellationToken);

        if (employee.Id == 0)
        {
            await _repository.InsertAsync(employee, autoSave: true, cancellationToken);
        }
        else
        {
            await _repository.UpdateAsync(employee, autoSave: true, cancellationToken);
        }
    }
}
