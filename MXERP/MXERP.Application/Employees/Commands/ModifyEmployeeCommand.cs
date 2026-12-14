using MXERP.Application.Abstractions.Locking;
using MXERP.Common.Consts;
using MXERP.Domain.Employees;
using Snow.DependencyInjection;
using Snow.Messaging;

namespace MXERP.Application.Employees.Commands;

/// <summary>
/// 修改员工命令(对应 Java ModifyEmployeeCommand)
/// <para>Java 侧 modify 只改条码/姓名/部门/性别/是否启用/备注, 不含员工号。</para>
/// </summary>
public sealed class ModifyEmployeeCommand : ICommand<long>
{
    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="id">员工Id</param>
    /// <param name="barCode">员工条码</param>
    /// <param name="name">员工姓名</param>
    /// <param name="departmentId">部门Id</param>
    /// <param name="gender">性别(true=女), 缺省 false</param>
    /// <param name="isEnable">是否启用, 缺省 false</param>
    /// <param name="remark">备注(可空)</param>
    public ModifyEmployeeCommand(long id, string barCode, string name, long departmentId, bool? gender, bool? isEnable, string? remark)
    {
        Id = id;
        BarCode = barCode;
        Name = name;
        DepartmentId = departmentId;
        Gender = gender ?? false;
        IsEnable = isEnable ?? false;
        Remark = remark;
    }

    /// <summary>
    /// 员工Id
    /// </summary>
    public long Id { get; private set; }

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
/// 修改员工命令处理器
/// </summary>
[TransientService]
public sealed class ModifyEmployeeCommandHandler : ICommandHandler<ModifyEmployeeCommand, long>
{
    private readonly IEmployeeDomainService _domainService;
    private readonly IEmployeeRepository _repository;

    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="domainService">员工领域服务</param>
    /// <param name="repository">员工仓储</param>
    public ModifyEmployeeCommandHandler(IEmployeeDomainService domainService, IEmployeeRepository repository)
    {
        _domainService = domainService;
        _repository = repository;
    }

    /// <inheritdoc />
    [DistributedLock(EntityConst.Employee, "command.Id")]
    public async Task<long> HandleAsync(ModifyEmployeeCommand command, CancellationToken cancellationToken)
    {
        Employee employee = await _domainService.ModifyAsync(
            command.Id,
            command.BarCode,
            command.Name,
            command.DepartmentId,
            command.Gender,
            command.IsEnable,
            command.Remark,
            cancellationToken);

        await _repository.UpdateAsync(employee, autoSave: true, cancellationToken);

        return employee.Id;
    }
}
