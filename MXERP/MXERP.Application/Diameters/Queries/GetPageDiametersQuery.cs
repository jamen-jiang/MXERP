using Snow.Application.Dtos;
using Snow.DependencyInjection;
using Snow.Messaging;

namespace MXERP.Application.Diameters.Queries;

/// <summary>
/// 分页查询直径列表(对应 Java 的 GetPageDiametersQuery)
/// </summary>
public sealed class GetPageDiametersQuery : PagedResultRequestDto, IQuery<PagedResultDto<DiameterDto>>
{
    /// <summary>
    /// 直径大小
    /// </summary>
    public int? Size { get; set; }

    /// <summary>
    /// 颜色
    /// </summary>
    public string? Color { get; set; }
}

/// <summary>
/// 分页查询直径列表处理器
/// </summary>
[TransientService]
public sealed class GetPageDiametersQueryHandler : IQueryHandler<GetPageDiametersQuery, PagedResultDto<DiameterDto>>
{
    private readonly IDiameterQueryService _queryService;

    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="queryService">直径查询服务</param>
    public GetPageDiametersQueryHandler(IDiameterQueryService queryService)
    {
        _queryService = queryService;
    }

    /// <inheritdoc />
    public Task<PagedResultDto<DiameterDto>> HandleAsync(GetPageDiametersQuery query, CancellationToken cancellationToken)
    {
        return _queryService.GetPageAsync(query, cancellationToken);
    }
}
