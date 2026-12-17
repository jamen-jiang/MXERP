using Snow.DependencyInjection;
using Snow.Exceptions;

namespace MXERP.Domain.Employees;

[ScopedService]
public class EmployeeDomainService
{
    private readonly EmployeeFactory _factory;
    private readonly IEmployeeRepository _repository;

    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="factory">员工工厂</param>
    /// <param name="repository">仓储</param>
    public EmployeeDomainService(EmployeeFactory factory, IEmployeeRepository repository)
    {
        _factory = factory ?? throw new ArgumentNullException(nameof(factory));
        _repository = repository ?? throw new ArgumentNullException(nameof(repository));
    }

    /// <summary>
    /// 修改员工(按Id查询后修改, 布尔性别)
    /// </summary>
    /// <param name="id">员工Id</param>
    /// <param name="barCode">员工条码</param>
    /// <param name="name">员工姓名</param>
    /// <param name="departmentId">部门Id</param>
    /// <param name="gender">性别(true=女)</param>
    /// <param name="isEnable">是否启用</param>
    /// <param name="remark">备注(可空)</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>返回员工</returns>
    public async Task<Employee> ModifyAsync(long id, string barCode, string name, long departmentId, bool gender, bool isEnable, string? remark, CancellationToken cancellationToken = default)
    {
        Employee? model = await _repository.FindAsync(id, cancellationToken);
        if (model is null)
        {
            throw new UserFriendlyException("员工不存在");
        }

        await ModifyAsync(model, barCode, name, departmentId, gender, isEnable, remark, cancellationToken);
        return model;
    }

    /// <summary>
    /// 修改员工(按Id查询后修改, 字符串性别)
    /// </summary>
    /// <param name="id">员工Id</param>
    /// <param name="barCode">员工条码</param>
    /// <param name="name">员工姓名</param>
    /// <param name="departmentId">部门Id</param>
    /// <param name="gender">性别字符串(可空)</param>
    /// <param name="isEnable">是否启用</param>
    /// <param name="remark">备注(可空)</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>返回员工</returns>
    public async Task<Employee> ModifyAsync(long id, string barCode, string name, long departmentId, string? gender, bool isEnable, string? remark, CancellationToken cancellationToken = default)
    {
        Employee? model = await _repository.FindAsync(id, cancellationToken);
        if (model is null)
        {
            throw new UserFriendlyException("员工不存在");
        }

        await ModifyAsync(model, barCode, name, departmentId, gender, isEnable, remark, cancellationToken);
        return model;
    }

    /// <summary>
    /// 修改员工(使用已有聚合, 布尔性别)
    /// </summary>
    /// <param name="employee">员工聚合</param>
    /// <param name="barCode">员工条码</param>
    /// <param name="name">员工姓名</param>
    /// <param name="departmentId">部门Id</param>
    /// <param name="gender">性别(true=女)</param>
    /// <param name="isEnable">是否启用</param>
    /// <param name="remark">备注(可空)</param>
    /// <param name="cancellationToken">取消令牌</param>
    public async Task ModifyAsync(Employee employee, string barCode, string name, long departmentId, bool gender, bool isEnable, string? remark, CancellationToken cancellationToken = default)
    {
        if (await _repository.IsExistByBarCodeExcludeIdAsync(barCode, employee.Id, cancellationToken))
        {
            throw new UserFriendlyException($"员工条码{barCode}已存在!");
        }

        employee.Modify(barCode, name, departmentId, gender, isEnable, remark);
    }

    /// <summary>
    /// 修改员工(使用已有聚合, 字符串性别)
    /// </summary>
    /// <param name="employee">员工聚合</param>
    /// <param name="barCode">员工条码</param>
    /// <param name="name">员工姓名</param>
    /// <param name="departmentId">部门Id</param>
    /// <param name="gender">性别字符串(可空)</param>
    /// <param name="isEnable">是否启用</param>
    /// <param name="remark">备注(可空)</param>
    /// <param name="cancellationToken">取消令牌</param>
    public async Task ModifyAsync(Employee employee, string barCode, string name, long departmentId, string? gender, bool isEnable, string? remark, CancellationToken cancellationToken = default)
    {
        if (await _repository.IsExistByBarCodeExcludeIdAsync(barCode, employee.Id, cancellationToken))
        {
            throw new UserFriendlyException($"员工条码{barCode}已存在!");
        }

        employee.Modify(barCode, name, departmentId, gender, isEnable, remark);
    }

    /// <summary>
    /// 导入生成: 员工存在则修改, 不存在则创建
    /// </summary>
    /// <param name="number">员工号</param>
    /// <param name="barCode">员工条码</param>
    /// <param name="name">员工姓名</param>
    /// <param name="departmentId">部门Id</param>
    /// <param name="gender">性别字符串(可空)</param>
    /// <param name="isEnable">是否启用</param>
    /// <param name="remark">备注(可空)</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>返回员工</returns>
    public async Task<Employee> ImportGenerateAsync(string number, string barCode, string name, long departmentId, string? gender, bool isEnable, string? remark, CancellationToken cancellationToken = default)
    {
        Employee? model = await _repository.GetByNumberAsync(number, cancellationToken);
        if (model is null)
        {
            model = await _factory.CreateAsync(number, barCode, name, departmentId, gender, isEnable, remark, cancellationToken);
        }
        else
        {
            await ModifyAsync(model, barCode, name, departmentId, gender, isEnable, remark, cancellationToken);
        }

        return model;
    }
}
