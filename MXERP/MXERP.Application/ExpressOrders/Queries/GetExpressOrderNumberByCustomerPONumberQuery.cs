using Snow.DependencyInjection;
using Snow.Exceptions;
using Snow.Messaging;

namespace MXERP.Application.ExpressOrders.Queries;

/// <summary>
/// 按客户PO号获取快递单号
/// </summary>
public sealed class GetExpressOrderNumberByCustomerPONumberQuery : IQuery<List<string>>
{
    /// <summary>
    /// 无参构造
    /// </summary>
    public GetExpressOrderNumberByCustomerPONumberQuery()
    {
    }

    /// <summary>
    /// 有参构造
    /// </summary>
    /// <param name="number">客户PO号</param>
    public GetExpressOrderNumberByCustomerPONumberQuery(string number)
    {
        Number = number;
    }

    /// <summary>
    /// 客户PO号
    /// </summary>
    public string Number { get; set; } = string.Empty;
}

/// <summary>
/// 按客户PO号获取快递单号查询处理器
/// </summary>
[TransientService]
public sealed class GetExpressOrderNumberByCustomerPONumberQueryHandler : IQueryHandler<GetExpressOrderNumberByCustomerPONumberQuery, List<string>>
{
    private readonly IExpressOrderQueryService _queryService;

    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="queryService">快递单查询服务</param>
    public GetExpressOrderNumberByCustomerPONumberQueryHandler(IExpressOrderQueryService queryService)
    {
        _queryService = queryService;
    }

    /// <inheritdoc />
    public async Task<List<string>> HandleAsync(GetExpressOrderNumberByCustomerPONumberQuery query, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(query);

        List<string> numbers = await _queryService.GetNumbersByCustomerPONumberAsync(query.Number, cancellationToken);
        if (numbers.Count == 0)
        {
            throw new UserFriendlyException("未匹配到快递单!");
        }

        return numbers;
    }
}
