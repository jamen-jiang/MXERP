using Snow.DependencyInjection;
using Snow.Exceptions;
using Snow.Messaging;

namespace MXERP.Application.Departments.Queries;

/// <summary>
/// 按Id取部门
/// </summary>
public sealed class GetDepartmentByIdQuery : IQuery<DepartmentDto>
{
    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="id">部门Id</param>
    public GetDepartmentByIdQuery(long id)
    {
        Id = id;
    }

    /// <summary>
    /// 部门Id
    /// </summary>
    public long Id { get; private set; }
}

/// <summary>
/// 按Id取部门查询处理器
/// </summary>
[TransientService]
public sealed class GetDepartmentByIdQueryHandler : IQueryHandler<GetDepartmentByIdQuery, DepartmentDto>
{
    private readonly IDepartmentQueryService _queryService;

    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="queryService">部门查询服务</param>
    public GetDepartmentByIdQueryHandler(IDepartmentQueryService queryService)
    {
        _queryService = queryService;
    }

    /// <inheritdoc />
    public async Task<DepartmentDto> HandleAsync(GetDepartmentByIdQuery query, CancellationToken cancellationToken)
    {
        return await _queryService.GetByIdAsync(query.Id, cancellationToken)
            ?? throw new UserFriendlyException("部门不存在!");
    }
}
