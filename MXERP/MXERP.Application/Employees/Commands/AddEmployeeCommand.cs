using MXERP.Domain.Employees;
using Snow.DependencyInjection;
using Snow.Messaging;

namespace MXERP.Application.Employees.Commands;

/// <summary>
/// 添加员工命令(对应 Java AddEmployeeCommand)
/// <para>性别/是否启用可空: Java 侧用 Objects.requireNonNullElse(x, false), 这里同样缺省为 false。</para>
/// </summary>
public class AddEmployeeCommand : ICommand<long>
{
    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="number">员工号</param>
    /// <param name="barCode">员工条码</param>
    /// <param name="name">员工姓名</param>
    /// <param name="departmentId">部门Id</param>
    /// <param name="gender">性别(true=女), 缺省 false</param>
    /// <param name="isEnable">是否启用, 缺省 false</param>
    /// <param name="remark">备注(可空)</param>
    public AddEmployeeCommand(string number, string barCode, string name, long departmentId, bool? gender, bool? isEnable, string? remark)
    {
        Number = number;
        BarCode = barCode;
        Name = name;
        DepartmentId = departmentId;
        Gender = gender ?? false;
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
    /// 部门Id
    /// </summary>
    public long DepartmentId { get; private set; }

    /// <summary>
    /// 性别(true=女)
    /// </summary>
    public bool Gender { get; private set; }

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
/// 添加员工命令处理器
/// </summary>
[TransientService]
public sealed class AddEmployeeCommandHandler : ICommandHandler<AddEmployeeCommand, long>
{
    private readonly IEmployeeFactory _factory;
    private readonly IEmployeeRepository _repository;

    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="factory">员工工厂</param>
    /// <param name="repository">员工仓储</param>
    public AddEmployeeCommandHandler(IEmployeeFactory factory, IEmployeeRepository repository)
    {
        _factory = factory;
        _repository = repository;
    }

    /// <inheritdoc />
    public async Task<long> HandleAsync(AddEmployeeCommand command, CancellationToken cancellationToken)
    {
        Employee employee = await _factory.CreateAsync(
            command.Number,
            command.BarCode,
            command.Name,
            command.DepartmentId,
            command.Gender,
            command.IsEnable,
            command.Remark,
            cancellationToken);

        await _repository.InsertAsync(employee, autoSave: true, cancellationToken);

        return employee.Id;
    }
}
