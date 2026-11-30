using System.Globalization;
using Snow.Application.Dtos;
using Snow.Messaging;

namespace MXERP.Application.Stores.Queries;

/// <summary>
/// 查询门店列表(下拉框用): 对应 Java 的 GetStoresQuery extends PageRequestWithUnique&lt;Object&gt;
/// <para><see cref="UniqueValues"/> 里的数字当 Id 用, 非数字当门店代码用, 命中的排前面 —— 与 Java 的 parseIds/parseCodes 一致。</para>
/// </summary>
public sealed class GetStoresQuery : PagedResultRequestDto, IQuery<List<StoreDto>>
{
    /// <summary>
    /// 门店代码(可空, 模糊匹配)
    /// </summary>
    public string? Code { get; set; }

    /// <summary>
    /// 唯一值列表(可空): 数字视为 Id, 其余视为门店代码
    /// </summary>
    public List<string>? UniqueValues { get; set; }

    /// <summary>
    /// 解析出数字 Id 列表(非数字忽略)
    /// </summary>
    /// <returns>Id 列表</returns>
    public List<long> ParseIds()
    {
        List<long> ids = new List<long>();
        if (UniqueValues is null)
        {
            return ids;
        }

        foreach (string item in UniqueValues)
        {
            if (long.TryParse(item, NumberStyles.Integer, CultureInfo.InvariantCulture, out long id))
            {
                ids.Add(id);
            }
        }

        return ids;
    }

    /// <summary>
    /// 解析出非数字的门店代码列表
    /// </summary>
    /// <returns>代码列表</returns>
    public List<string> ParseCodes()
    {
        List<string> codes = new List<string>();
        if (UniqueValues is null)
        {
            return codes;
        }

        foreach (string item in UniqueValues)
        {
            if (!long.TryParse(item, NumberStyles.Integer, CultureInfo.InvariantCulture, out _))
            {
                codes.Add(item);
            }
        }

        return codes;
    }
}

/// <summary>
/// 查询门店列表处理器
/// </summary>
public sealed class GetStoresQueryHandler : IQueryHandler<GetStoresQuery, List<StoreDto>>
{
    private readonly IStoreQueryService _queryService;

    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="queryService">门店查询服务</param>
    public GetStoresQueryHandler(IStoreQueryService queryService)
    {
        _queryService = queryService;
    }

    /// <inheritdoc />
    public Task<List<StoreDto>> HandleAsync(GetStoresQuery query, CancellationToken cancellationToken)
    {
        return _queryService.GetListAsync(query, cancellationToken);
    }
}
