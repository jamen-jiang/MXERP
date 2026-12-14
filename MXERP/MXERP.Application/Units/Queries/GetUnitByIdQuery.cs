using Snow.DependencyInjection;
using Snow.Exceptions;
using Snow.Messaging;

namespace MXERP.Application.Units.Queries;

/// <summary>
/// 按Id查询单位(对应 Java 的 GetUnitByIdQuery)
/// </summary>
public sealed class GetUnitByIdQuery : IQuery<UnitDto>
{
    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="id">单位Id</param>
    public GetUnitByIdQuery(long id)
    {
        Id = id;
    }

    /// <summary>
    /// 单位Id
    /// </summary>
    public long Id { get; private set; }
}

/// <summary>
/// 按Id查询单位处理器
/// </summary>
[TransientService]
public sealed class GetUnitByIdQueryHandler : IQueryHandler<GetUnitByIdQuery, UnitDto>
{
    private readonly IUnitQueryService _queryService;

    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="queryService">单位查询服务</param>
    public GetUnitByIdQueryHandler(IUnitQueryService queryService)
    {
        _queryService = queryService;
    }

    /// <inheritdoc />
    public async Task<UnitDto> HandleAsync(GetUnitByIdQuery query, CancellationToken cancellationToken)
    {
        return await _queryService.GetByIdAsync(query.Id, cancellationToken)
            ?? throw new UserFriendlyException("单位不存在!");
    }
}
