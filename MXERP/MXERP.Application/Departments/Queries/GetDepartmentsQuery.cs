using Snow.Messaging;

namespace MXERP.Application.Departments.Queries;

/// <summary>
/// 获取部门列表(对应 Java 的 GetDepartmentsQuery)
/// <para>公司Id / 父Id 都可空, 为空表示不参与过滤。</para>
/// </summary>
public sealed class GetDepartmentsQuery : IQuery<List<DepartmentDto>>
{
    /// <summary>
    /// 公司Id(可空, 大于 0 才参与过滤, 与 Java 侧 Mapper 的判断一致)
    /// </summary>
    public long? CompanyId { get; set; }

    /// <summary>
    /// 父Id(可空, 非空才参与过滤)
    /// </summary>
    public long? ParentId { get; set; }
}

/// <summary>
/// 获取部门列表查询处理器
/// </summary>
public sealed class GetDepartmentsQueryHandler : IQueryHandler<GetDepartmentsQuery, List<DepartmentDto>>
{
    private readonly IDepartmentQueryService _queryService;

    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="queryService">部门查询服务</param>
    public GetDepartmentsQueryHandler(IDepartmentQueryService queryService)
    {
        _queryService = queryService;
    }

    /// <inheritdoc />
    public Task<List<DepartmentDto>> HandleAsync(GetDepartmentsQuery query, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(query);

        return _queryService.GetListAsync(query, cancellationToken);
    }
}
