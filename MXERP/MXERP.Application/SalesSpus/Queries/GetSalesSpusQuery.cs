using System.Globalization;
using Snow.Application.Dtos;
using Snow.Messaging;

namespace MXERP.Application.SalesSpus.Queries;

/// <summary>
/// 查询销售产品列表(下拉框用): 对应 Java GetSalesSpusQuery extends PageRequestWithUnique&lt;Object&gt;
/// <para><see cref="UniqueValues"/> 里的数字当 Id 用, 非数字当销售产品代码用, 命中的排前面。</para>
/// </summary>
public sealed class GetSalesSpusQuery : PagedResultRequestDto, IQuery<List<SalesSpuDto>>
{
    /// <summary>
    /// 产品类型(可空)
    /// </summary>
    public string? ProductType { get; set; }

    /// <summary>
    /// 公司Id(可空)
    /// </summary>
    public long? CompanyId { get; set; }

    /// <summary>
    /// 销售产品代码(可空, 模糊匹配)
    /// </summary>
    public string? Code { get; set; }

    /// <summary>
    /// 唯一值列表(可空): 数字视为 Id, 其余视为销售产品代码
    /// </summary>
    public List<string>? UniqueValues { get; set; }

    /// <summary>
    /// 解析出数字 Id 列表(非数字忽略)
    /// </summary>
    /// <returns>Id 列表</returns>
    public List<long> ParseIds()
    {
        List<long> ids = [];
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
    /// 解析出非数字的销售产品代码列表
    /// </summary>
    /// <returns>代码列表</returns>
    public List<string> ParseCodes()
    {
        List<string> codes = [];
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
/// 查询销售产品列表处理器
/// </summary>
public sealed class GetSalesSpusQueryHandler : IQueryHandler<GetSalesSpusQuery, List<SalesSpuDto>>
{
    private readonly ISalesSpuQueryService _queryService;

    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="queryService">销售产品查询服务</param>
    public GetSalesSpusQueryHandler(ISalesSpuQueryService queryService)
    {
        _queryService = queryService;
    }

    /// <inheritdoc />
    public Task<List<SalesSpuDto>> HandleAsync(GetSalesSpusQuery query, CancellationToken cancellationToken = default)
    {
        return _queryService.GetListAsync(query, cancellationToken);
    }
}
