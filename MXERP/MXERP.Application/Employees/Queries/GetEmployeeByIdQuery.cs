using Snow.DependencyInjection;
using Snow.Exceptions;
using Snow.Messaging;

namespace MXERP.Application.Employees.Queries;

/// <summary>
/// 按Id取员工
/// </summary>
public sealed class GetEmployeeByIdQuery : IQuery<EmployeeDto>
{
    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="id">员工Id</param>
    public GetEmployeeByIdQuery(long id)
    {
        Id = id;
    }

    /// <summary>
    /// 员工Id
    /// </summary>
    public long Id { get; private set; }
}

/// <summary>
/// 按Id取员工查询处理器
/// </summary>
[TransientService]
public sealed class GetEmployeeByIdQueryHandler : IQueryHandler<GetEmployeeByIdQuery, EmployeeDto>
{
    private readonly IEmployeeQueryService _queryService;

    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="queryService">员工查询服务</param>
    public GetEmployeeByIdQueryHandler(IEmployeeQueryService queryService)
    {
        _queryService = queryService;
    }

    /// <inheritdoc />
    public async Task<EmployeeDto> HandleAsync(GetEmployeeByIdQuery query, CancellationToken cancellationToken)
    {
        return await _queryService.GetByIdAsync(query.Id, cancellationToken)
            ?? throw new UserFriendlyException("员工不存在!");
    }
}
