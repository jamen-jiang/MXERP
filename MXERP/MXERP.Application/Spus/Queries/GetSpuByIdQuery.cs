using Snow.DependencyInjection;
using Snow.Exceptions;
using Snow.Messaging;

namespace MXERP.Application.Spus.Queries;

/// <summary>
/// 按Id查询产品
/// </summary>
public sealed class GetSpuByIdQuery : IQuery<SpuDto>
{
    /// <summary>
    /// 供模型绑定使用的无参构造器
    /// </summary>
    public GetSpuByIdQuery()
    {
    }

    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="id">产品Id</param>
    public GetSpuByIdQuery(long id)
    {
        Id = id;
    }

    /// <summary>
    /// 产品Id
    /// </summary>
    public long Id { get; set; }
}

/// <summary>
/// 按Id查询产品处理器
/// </summary>
[TransientService]
public sealed class GetSpuByIdQueryHandler : IQueryHandler<GetSpuByIdQuery, SpuDto>
{
    private readonly ISpuQueryService _queryService;

    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="queryService">产品查询服务</param>
    public GetSpuByIdQueryHandler(ISpuQueryService queryService)
    {
        _queryService = queryService;
    }

    /// <inheritdoc />
    public async Task<SpuDto> HandleAsync(GetSpuByIdQuery query, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(query);

        SpuDto? dto = await _queryService.GetByIdAsync(query.Id, cancellationToken);
        if (dto is null)
        {
            throw new UserFriendlyException("产品不存在!");
        }

        return dto;
    }
}
