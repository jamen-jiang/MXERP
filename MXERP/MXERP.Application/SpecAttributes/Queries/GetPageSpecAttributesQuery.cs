using Snow.Application.Dtos;
using Snow.DependencyInjection;
using Snow.Messaging;

namespace MXERP.Application.SpecAttributes.Queries;

/// <summary>
/// 分页查询属性: 分页字段来自 <see cref="PagedResultRequestDto"/>(pageIndex / pageSize, 页码从 1 开始)
/// </summary>
public sealed class GetPageSpecAttributesQuery : PagedResultRequestDto, IQuery<PagedResultDto<SpecAttributeDto>>
{
    /// <summary>
    /// 产品类型(必填, 精确匹配)
    /// </summary>
    public string ProductType { get; set; } = string.Empty;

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
public sealed class GetPageSpecAttributesQueryHandler : IQueryHandler<GetPageSpecAttributesQuery, PagedResultDto<SpecAttributeDto>>
{
    private readonly ISpecAttributeQueryService _queryService;

    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="queryService">属性查询服务</param>
    public GetPageSpecAttributesQueryHandler(ISpecAttributeQueryService queryService)
    {
        _queryService = queryService;
    }

    /// <inheritdoc />
    public Task<PagedResultDto<SpecAttributeDto>> HandleAsync(GetPageSpecAttributesQuery query, CancellationToken cancellationToken)
    {
        return _queryService.GetPageAsync(query, cancellationToken);
    }
}
