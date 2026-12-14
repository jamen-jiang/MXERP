using Snow.DependencyInjection;
using Snow.Exceptions;
using Snow.Messaging;

namespace MXERP.Application.SpuBrands.Queries;

/// <summary>
/// 按Id查询产品品牌
/// </summary>
public sealed class GetSpuBrandByIdQuery : IQuery<SpuBrandDto>
{
    /// <summary>
    /// 品牌Id
    /// </summary>
    public long Id { get; set; }

    /// <summary>
    /// 无参构造
    /// </summary>
    public GetSpuBrandByIdQuery()
    {
    }

    /// <summary>
    /// 有参构造
    /// </summary>
    /// <param name="id">品牌Id</param>
    public GetSpuBrandByIdQuery(long id)
    {
        Id = id;
    }
}

/// <summary>
/// 按Id查询产品品牌处理器
/// </summary>
[TransientService]
public sealed class GetSpuBrandByIdQueryHandler : IQueryHandler<GetSpuBrandByIdQuery, SpuBrandDto>
{
    private readonly ISpuBrandQueryService _queryService;

    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="queryService">品牌查询服务</param>
    public GetSpuBrandByIdQueryHandler(ISpuBrandQueryService queryService)
    {
        _queryService = queryService;
    }

    /// <inheritdoc />
    public async Task<SpuBrandDto> HandleAsync(GetSpuBrandByIdQuery query, CancellationToken cancellationToken)
    {
        SpuBrandDto? response = await _queryService.GetByIdAsync(query.Id, cancellationToken);
        if (response is null)
        {
            throw new UserFriendlyException("品牌不存在!");
        }

        return response;
    }
}
