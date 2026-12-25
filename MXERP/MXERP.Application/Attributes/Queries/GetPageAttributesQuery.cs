using Snow.Application.Dtos;
using Snow.DependencyInjection;
using Snow.Messaging;

namespace MXERP.Application.Attributes.Queries;

/// <summary>
/// 分页查询属性: 分页字段来自 <see cref="PagedResultRequestDto"/>(pageIndex / pageSize, 页码从 1 开始)
/// </summary>
public sealed class GetPageAttributesQuery : PagedResultRequestDto, IQuery<PagedResultDto<AttributeDto>>
{
    /// <summary>
    /// 产品类型(必填, 精确匹配)
    /// </summary>
    public string ProductType { get; set; } = string.Empty;

    /// <summary>
    /// 实体类型:Sku或Spu(可空, 精确匹配)
    /// </summary>
    public string? EntityType { get; set; }

    /// <summary>
    /// 属性代码(可空, 模糊匹配)
    /// </summary>
    public string? Code { get; set; }

    /// <summary>
    /// 属性名称(可空, 模糊匹配)
    /// </summary>
    public string? Name { get; set; }
}

/// <summary>
/// 分页查询属性处理器
/// </summary>
[TransientService]
public sealed class GetPageAttributesQueryHandler : IQueryHandler<GetPageAttributesQuery, PagedResultDto<AttributeDto>>
{
    private readonly IAttributeQueryService _queryService;

    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="queryService">属性查询服务</param>
    public GetPageAttributesQueryHandler(IAttributeQueryService queryService)
    {
        _queryService = queryService;
    }

    /// <inheritdoc />
    public Task<PagedResultDto<AttributeDto>> HandleAsync(GetPageAttributesQuery query, CancellationToken cancellationToken)
    {
        return _queryService.GetPageAsync(query, cancellationToken);
    }
}
