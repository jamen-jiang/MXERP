using Snow.DependencyInjection;
using Snow.Exceptions;
using Snow.Messaging;

namespace MXERP.Application.Diameters.Queries;

/// <summary>
/// 按Id查询直径(对应 Java 的 GetDiameterByIdQuery)
/// </summary>
public sealed class GetDiameterByIdQuery : IQuery<DiameterDto>
{
    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="id">直径Id</param>
    public GetDiameterByIdQuery(long id)
    {
        Id = id;
    }

    /// <summary>
    /// 直径Id
    /// </summary>
    public long Id { get; private set; }
}

/// <summary>
/// 按Id查询直径处理器
/// </summary>
[TransientService]
public sealed class GetDiameterByIdQueryHandler : IQueryHandler<GetDiameterByIdQuery, DiameterDto>
{
    private readonly IDiameterQueryService _queryService;

    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="queryService">直径查询服务</param>
    public GetDiameterByIdQueryHandler(IDiameterQueryService queryService)
    {
        _queryService = queryService;
    }

    /// <inheritdoc />
    public async Task<DiameterDto> HandleAsync(GetDiameterByIdQuery query, CancellationToken cancellationToken)
    {
        return await _queryService.GetByIdAsync(query.Id, cancellationToken)
            ?? throw new UserFriendlyException("直径不存在!");
    }
}
