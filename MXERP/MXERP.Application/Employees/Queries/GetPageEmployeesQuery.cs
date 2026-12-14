using Snow.Application.Dtos;
using Snow.DependencyInjection;
using Snow.Messaging;

namespace MXERP.Application.Employees.Queries;

/// <summary>
/// 分页查询员工: 分页字段来自 <see cref="PagedResultRequestDto"/>(pageIndex / pageSize, 页码从 1 开始)
/// </summary>
public sealed class GetPageEmployeesQuery : PagedResultRequestDto, IQuery<PagedResultDto<EmployeeDto>>
{
    /// <summary>
    /// 部门Id(可空)
    /// </summary>
    public long? DepartmentId { get; set; }

    /// <summary>
    /// 姓名(可空, 模糊匹配)
    /// </summary>
    public string? Name { get; set; }

    /// <summary>
    /// 编号(可空, 模糊匹配)
    /// </summary>
    public string? Number { get; set; }

    /// <summary>
    /// 条码(可空, 模糊匹配)
    /// </summary>
    public string? BarCode { get; set; }

    /// <summary>
    /// 是否启用(可空)
    /// </summary>
    public bool? IsEnable { get; set; }
}

/// <summary>
/// 分页查询员工处理器
/// </summary>
[TransientService]
public sealed class GetPageEmployeesQueryHandler : IQueryHandler<GetPageEmployeesQuery, PagedResultDto<EmployeeDto>>
{
    private readonly IEmployeeQueryService _queryService;

    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="queryService">员工查询服务</param>
    public GetPageEmployeesQueryHandler(IEmployeeQueryService queryService)
    {
        _queryService = queryService;
    }

    /// <inheritdoc />
    public Task<PagedResultDto<EmployeeDto>> HandleAsync(GetPageEmployeesQuery query, CancellationToken cancellationToken)
    {
        return _queryService.GetPageAsync(query, cancellationToken);
    }
}
