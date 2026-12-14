using Snow.DependencyInjection;
using Snow.Messaging;

namespace MXERP.Application.Employees.Queries;

/// <summary>
/// 查询员工列表(下拉框用): 对应 Java 的 GetEmployeesQuery, 本身没有任何查询条件
/// </summary>
public sealed class GetEmployeesQuery : IQuery<List<EmployeeDto>>
{
}

/// <summary>
/// 查询员工列表处理器
/// </summary>
[TransientService]
public sealed class GetEmployeesQueryHandler : IQueryHandler<GetEmployeesQuery, List<EmployeeDto>>
{
    private readonly IEmployeeQueryService _queryService;

    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="queryService">员工查询服务</param>
    public GetEmployeesQueryHandler(IEmployeeQueryService queryService)
    {
        _queryService = queryService;
    }

    /// <inheritdoc />
    public Task<List<EmployeeDto>> HandleAsync(GetEmployeesQuery query, CancellationToken cancellationToken)
    {
        return _queryService.GetListAsync(query, cancellationToken);
    }
}
