using Snow.DependencyInjection;
using Snow.Messaging;

namespace MXERP.Application.TripleInvoices.Queries;

/// <summary>
/// 按零售单Id查询三联发票
/// </summary>
public sealed class GetTripleInvoiceByRetailOrderIdQuery : IQuery<TripleInvoiceDto?>
{
    /// <summary>
    /// 构造器(供反序列化使用)
    /// </summary>
    public GetTripleInvoiceByRetailOrderIdQuery()
    {
    }

    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="retailOrderId">零售单Id</param>
    public GetTripleInvoiceByRetailOrderIdQuery(long retailOrderId)
    {
        RetailOrderId = retailOrderId;
    }

    /// <summary>
    /// 零售单Id
    /// </summary>
    public long RetailOrderId { get; set; }
}

/// <summary>
/// 按零售单Id查询三联发票处理器
/// </summary>
[TransientService]
public sealed class GetTripleInvoiceByRetailOrderIdQueryHandler : IQueryHandler<GetTripleInvoiceByRetailOrderIdQuery, TripleInvoiceDto?>
{
    private readonly ITripleInvoiceQueryService _queryService;

    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="queryService">三联发票查询服务</param>
    public GetTripleInvoiceByRetailOrderIdQueryHandler(ITripleInvoiceQueryService queryService)
    {
        _queryService = queryService;
    }

    /// <summary>
    /// 处理
    /// </summary>
    /// <param name="query">查询条件</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>三联发票, 不存在返回 null</returns>
    public Task<TripleInvoiceDto?> HandleAsync(GetTripleInvoiceByRetailOrderIdQuery query, CancellationToken cancellationToken)
    {
        return _queryService.GetByRetailOrderIdAsync(query.RetailOrderId, cancellationToken);
    }
}
