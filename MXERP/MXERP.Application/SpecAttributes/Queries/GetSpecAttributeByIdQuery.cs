using Snow.DependencyInjection;
using Snow.Exceptions;
using Snow.Messaging;

namespace MXERP.Application.SpecAttributes.Queries;

/// <summary>
/// 按Id查询属性
/// </summary>
public sealed class GetSpecAttributeByIdQuery : IQuery<SpecAttributeDto>
{
    /// <summary>
    /// 构造器
    /// </summary>
    public GetSpecAttributeByIdQuery()
    {
    }

    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="id">属性Id</param>
    public GetSpecAttributeByIdQuery(long id)
    {
        Id = id;
    }

    /// <summary>
    /// 属性Id
    /// </summary>
    public long Id { get; set; }
}

/// <summary>
/// 按Id查询属性处理器
/// </summary>
[TransientService]
public sealed class GetSpecAttributeByIdQueryHandler : IQueryHandler<GetSpecAttributeByIdQuery, SpecAttributeDto>
{
    private readonly ISpecAttributeQueryService _queryService;

    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="queryService">属性查询服务</param>
    public GetSpecAttributeByIdQueryHandler(ISpecAttributeQueryService queryService)
    {
        _queryService = queryService;
    }

    /// <inheritdoc />
    public async Task<SpecAttributeDto> HandleAsync(GetSpecAttributeByIdQuery query, CancellationToken cancellationToken)
    {
        return await _queryService.GetByIdAsync(query.Id, cancellationToken) ?? throw new UserFriendlyException("属性不存在!");
    }
}
