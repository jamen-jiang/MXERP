using MXERP.Application.Common.Dtos;
using Snow.DependencyInjection;
using Snow.Messaging;

namespace MXERP.Application.Dictionaries.Queries;

/// <summary>
/// 获取所有字典下拉框列表
/// </summary>
public sealed class GetDictionaryComboBoxsQuery : IQuery<List<ComboBoxDto>>
{
}

/// <summary>
/// 获取所有字典下拉框列表处理器
/// </summary>
[TransientService]
public sealed class GetDictionaryComboBoxsQueryHandler : IQueryHandler<GetDictionaryComboBoxsQuery, List<ComboBoxDto>>
{
    private readonly IDictionaryQueryService _queryService;

    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="queryService">字典查询服务</param>
    public GetDictionaryComboBoxsQueryHandler(IDictionaryQueryService queryService)
    {
        _queryService = queryService;
    }

    /// <inheritdoc />
    public Task<List<ComboBoxDto>> HandleAsync(GetDictionaryComboBoxsQuery query, CancellationToken cancellationToken)
    {
        return _queryService.GetComboBoxsAsync(cancellationToken);
    }
}
