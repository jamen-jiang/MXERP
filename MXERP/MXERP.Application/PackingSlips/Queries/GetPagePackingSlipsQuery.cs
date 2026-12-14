using Snow.Application.Dtos;
using Snow.DependencyInjection;
using Snow.Messaging;

namespace MXERP.Application.PackingSlips.Queries;

/// <summary>
/// 分页查询装箱单(对应 Java GetPagePackingSlipsQuery)
/// </summary>
public sealed class GetPagePackingSlipsQuery : PackingSlipQueryRequest, IQuery<PagedResultDto<PackingSlipDto>>
{
}

/// <summary>
/// 分页查询装箱单处理器
/// </summary>
[TransientService]
public sealed class GetPagePackingSlipsQueryHandler : IQueryHandler<GetPagePackingSlipsQuery, PagedResultDto<PackingSlipDto>>
{
    private readonly IPackingSlipQueryService _packingSlipQueryService;

    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="packingSlipQueryService">装箱单查询服务</param>
    public GetPagePackingSlipsQueryHandler(IPackingSlipQueryService packingSlipQueryService)
    {
        _packingSlipQueryService = packingSlipQueryService;
    }

    /// <inheritdoc />
    public Task<PagedResultDto<PackingSlipDto>> HandleAsync(GetPagePackingSlipsQuery query, CancellationToken cancellationToken = default)
    {
        return _packingSlipQueryService.GetPageAsync(query, cancellationToken);
    }
}
