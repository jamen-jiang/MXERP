using Snow.Application.Dtos;
using Snow.Messaging;

namespace MXERP.Application.Dictionaries.Queries;

/// <summary>
/// 分页获取字典列表: 分页字段来自 <see cref="PagedResultRequestDto"/>(pageIndex / pageSize, 页码从 1 开始)
/// </summary>
public sealed class GetPageDictionariesQuery : PagedResultRequestDto, IQuery<PagedResultDto<DictionaryDto>>
{
    /// <summary>
    /// 字典类型(可空, 模糊匹配)
    /// </summary>
    public string? Category { get; set; }

    /// <summary>
    /// 字典类型名称(可空, 模糊匹配)
    /// </summary>
    public string? Name { get; set; }
}

/// <summary>
/// 分页获取字典列表处理器
/// </summary>
public sealed class GetPageDictionariesQueryHandler : IQueryHandler<GetPageDictionariesQuery, PagedResultDto<DictionaryDto>>
{
    private readonly IDictionaryQueryService _queryService;

    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="queryService">字典查询服务</param>
    public GetPageDictionariesQueryHandler(IDictionaryQueryService queryService)
    {
        _queryService = queryService;
    }

    /// <inheritdoc />
    public Task<PagedResultDto<DictionaryDto>> HandleAsync(GetPageDictionariesQuery query, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(query);

        return _queryService.GetPageAsync(query, cancellationToken);
    }
}
