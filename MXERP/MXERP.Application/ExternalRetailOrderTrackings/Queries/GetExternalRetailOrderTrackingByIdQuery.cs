using Snow.DependencyInjection;
using Snow.Exceptions;
using Snow.Messaging;

namespace MXERP.Application.ExternalRetailOrderTrackings.Queries;

/// <summary>
/// 按Id查询外部散镜订单跟踪
/// </summary>
public sealed class GetExternalRetailOrderTrackingByIdQuery : IQuery<ExternalRetailOrderTrackingDto>
{
    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="id">跟踪Id</param>
    public GetExternalRetailOrderTrackingByIdQuery(long id)
    {
        Id = id;
    }

    /// <summary>
    /// 跟踪Id
    /// </summary>
    public long Id { get; }
}

/// <summary>
/// 按Id查询外部散镜订单跟踪处理器
/// </summary>
[TransientService]
public sealed class GetExternalRetailOrderTrackingByIdQueryHandler : IQueryHandler<GetExternalRetailOrderTrackingByIdQuery, ExternalRetailOrderTrackingDto>
{
    private readonly IExternalRetailOrderTrackingQueryService _queryService;

    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="queryService">查询服务</param>
    public GetExternalRetailOrderTrackingByIdQueryHandler(IExternalRetailOrderTrackingQueryService queryService)
    {
        _queryService = queryService;
    }

    /// <inheritdoc />
    public async Task<ExternalRetailOrderTrackingDto> HandleAsync(GetExternalRetailOrderTrackingByIdQuery query, CancellationToken cancellationToken = default)
    {
        return await _queryService.GetByIdAsync(query.Id, cancellationToken)
            ?? throw new UserFriendlyException("外部散镜订单跟踪不存在!");
    }
}
