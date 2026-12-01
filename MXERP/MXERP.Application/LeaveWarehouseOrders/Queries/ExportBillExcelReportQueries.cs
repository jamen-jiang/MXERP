using MXERP.Common.Responses;
using Snow.Messaging;

namespace MXERP.Application.LeaveWarehouseOrders.Queries;

/// <summary>
/// 导出InvoiceBill(Excel打包zip)查询: 对应 Java 的 ExportInvoiceBillExcelQuery
/// <para>与 <see cref="ExportInvoiceBillQuery"/> 同源, 只是把 Java 那个独立端点补齐; 实际渲染复用同一个处理器。</para>
/// </summary>
public sealed class ExportInvoiceBillExcelQuery : IQuery<FileDto>
{
    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="ids">出仓单Id列表</param>
    /// <param name="isShowTitle">是否显示抬头(可空)</param>
    public ExportInvoiceBillExcelQuery(List<long>? ids, bool? isShowTitle)
    {
        Ids = ids ?? [];
        IsShowTitle = isShowTitle;
    }

    /// <summary>
    /// 出仓单Id列表
    /// </summary>
    public List<long> Ids { get; }

    /// <summary>
    /// 是否显示抬头(可空)
    /// </summary>
    public bool? IsShowTitle { get; }
}

/// <summary>
/// 导出InvoiceBill(Excel打包zip)查询处理器
/// </summary>
public sealed class ExportInvoiceBillExcelQueryHandler : IQueryHandler<ExportInvoiceBillExcelQuery, FileDto>
{
    private readonly IQueryBus _queryBus;

    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="queryBus">查询总线</param>
    public ExportInvoiceBillExcelQueryHandler(IQueryBus queryBus)
    {
        _queryBus = queryBus;
    }

    /// <summary>
    /// 处理导出InvoiceBill(Excel打包zip)查询: 逐单渲染 xlsx 再打包 zip
    /// </summary>
    /// <param name="query">查询条件</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>文件(zip)</returns>
    public Task<FileDto> HandleAsync(ExportInvoiceBillExcelQuery query, CancellationToken cancellationToken = default)
    {
        return _queryBus.QueryAsync(new ExportInvoiceBillQuery(query.Ids, query.IsShowTitle), cancellationToken);
    }
}

/// <summary>
/// 导出对账单(Excel)查询: 对应 Java 的 ExportStatementBillExcelQuery
/// <para>与 <see cref="ExportStatementBillQuery"/> 同源, 单文件 xlsx, 不打包。</para>
/// </summary>
public sealed class ExportStatementBillExcelQuery : IQuery<FileDto>
{
    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="month">月份(yyyy-MM)</param>
    /// <param name="companyId">公司Id</param>
    /// <param name="isShowTitle">是否显示抬头(可空)</param>
    public ExportStatementBillExcelQuery(string? month, long companyId, bool? isShowTitle)
    {
        Month = month;
        CompanyId = companyId;
        IsShowTitle = isShowTitle;
    }

    /// <summary>
    /// 月份(yyyy-MM)
    /// </summary>
    public string? Month { get; }

    /// <summary>
    /// 公司Id
    /// </summary>
    public long CompanyId { get; }

    /// <summary>
    /// 是否显示抬头(可空)
    /// </summary>
    public bool? IsShowTitle { get; }
}

/// <summary>
/// 导出对账单(Excel)查询处理器
/// </summary>
public sealed class ExportStatementBillExcelQueryHandler : IQueryHandler<ExportStatementBillExcelQuery, FileDto>
{
    private readonly IQueryBus _queryBus;

    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="queryBus">查询总线</param>
    public ExportStatementBillExcelQueryHandler(IQueryBus queryBus)
    {
        _queryBus = queryBus;
    }

    /// <summary>
    /// 处理导出对账单(Excel)查询
    /// </summary>
    /// <param name="query">查询条件</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>文件(xlsx)</returns>
    public Task<FileDto> HandleAsync(ExportStatementBillExcelQuery query, CancellationToken cancellationToken = default)
    {
        return _queryBus.QueryAsync(new ExportStatementBillQuery(query.Month, query.CompanyId, query.IsShowTitle), cancellationToken);
    }
}
