using Snow.DependencyInjection;
using Snow.Exceptions;
using Snow.Messaging;

namespace MXERP.Application.PackingSlips.Queries;

/// <summary>
/// 按Id取装箱单查询(对应 Java GetPackingSlipByIdQuery)
/// </summary>
public sealed class GetPackingSlipByIdQuery : IQuery<PackingSlipDto>
{
    /// <summary>
    /// 构造器
    /// </summary>
    public GetPackingSlipByIdQuery()
    {
    }

    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="id">装箱单Id</param>
    public GetPackingSlipByIdQuery(long id)
    {
        Id = id;
    }

    /// <summary>
    /// 装箱单Id
    /// </summary>
    public long Id { get; set; }
}

/// <summary>
/// 按Id取装箱单查询处理器
/// </summary>
[TransientService]
public sealed class GetPackingSlipByIdQueryHandler : IQueryHandler<GetPackingSlipByIdQuery, PackingSlipDto>
{
    private readonly IPackingSlipQueryService _packingSlipQueryService;

    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="packingSlipQueryService">装箱单查询服务</param>
    public GetPackingSlipByIdQueryHandler(IPackingSlipQueryService packingSlipQueryService)
    {
        _packingSlipQueryService = packingSlipQueryService;
    }

    /// <inheritdoc />
    public async Task<PackingSlipDto> HandleAsync(GetPackingSlipByIdQuery query, CancellationToken cancellationToken = default)
    {
        PackingSlipDto? model = await _packingSlipQueryService.GetByIdAsync(query.Id, cancellationToken);

        return model ?? throw new UserFriendlyException("装箱单不存在!");
    }
}
