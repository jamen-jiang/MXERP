using Snow.DependencyInjection;
using Snow.Exceptions;
using Snow.Messaging;

namespace MXERP.Application.Dictionaries.Queries;

/// <summary>
/// 按Id获取字典
/// </summary>
public sealed class GetDictionaryByIdQuery : IQuery<DictionaryDto>
{
    /// <summary>
    /// 构造器
    /// </summary>
    public GetDictionaryByIdQuery()
    {
    }

    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="id">字典Id</param>
    public GetDictionaryByIdQuery(long id)
    {
        Id = id;
    }

    /// <summary>
    /// 字典Id
    /// </summary>
    public long Id { get; set; }
}

/// <summary>
/// 按Id查询字典处理器
/// </summary>
[TransientService]
public sealed class GetDictionaryByIdQueryHandler : IQueryHandler<GetDictionaryByIdQuery, DictionaryDto>
{
    private readonly IDictionaryQueryService _queryService;

    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="queryService">字典查询服务</param>
    public GetDictionaryByIdQueryHandler(IDictionaryQueryService queryService)
    {
        _queryService = queryService;
    }

    /// <inheritdoc />
    public async Task<DictionaryDto> HandleAsync(GetDictionaryByIdQuery query, CancellationToken cancellationToken)
    {
        DictionaryDto? dto = await _queryService.GetByIdAsync(query.Id, cancellationToken);
        return dto ?? throw new UserFriendlyException("字典不存在!");
    }
}
