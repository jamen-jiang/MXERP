using MXERP.Common.Exceptions;
using Snow.Messaging;

namespace MXERP.Application.Attributes.Queries;

/// <summary>
/// 按Id查询属性
/// </summary>
public sealed class GetAttributeByIdQuery : IQuery<AttributeDto>
{
    /// <summary>
    /// 构造器
    /// </summary>
    public GetAttributeByIdQuery()
    {
    }

    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="id">属性Id</param>
    public GetAttributeByIdQuery(long id)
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
public sealed class GetAttributeByIdQueryHandler : IQueryHandler<GetAttributeByIdQuery, AttributeDto>
{
    private readonly IAttributeQueryService _queryService;

    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="queryService">属性查询服务</param>
    public GetAttributeByIdQueryHandler(IAttributeQueryService queryService)
    {
        _queryService = queryService;
    }

    /// <inheritdoc />
    public async Task<AttributeDto> HandleAsync(GetAttributeByIdQuery query, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(query);

        return await _queryService.GetByIdAsync(query.Id, cancellationToken) ?? throw new ApiException("属性不存在!");
    }
}
