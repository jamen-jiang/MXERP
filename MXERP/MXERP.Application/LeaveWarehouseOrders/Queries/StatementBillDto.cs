namespace MXERP.Application.LeaveWarehouseOrders.Queries;

/// <summary>
/// 对账单: 与 Java 侧 StatementBill 字段一致
/// </summary>
public sealed class StatementBillDto
{
    /// <summary>
    /// Id
    /// </summary>
    public long Id { get; set; }

    /// <summary>
    /// 公司Id
    /// </summary>
    public long CompanyId { get; set; }

    /// <summary>
    /// 公司代码
    /// </summary>
    public string CompanyCode { get; set; } = string.Empty;

    /// <summary>
    /// 公司名称
    /// </summary>
    public string CompanyName { get; set; } = string.Empty;

    /// <summary>
    /// 公司账户地址(可空)
    /// </summary>
    public string? CompanyBillingAddress { get; set; }

    /// <summary>
    /// 公司支付方式(可空)
    /// </summary>
    public string? CompanyPayMode { get; set; }

    /// <summary>
    /// 开票数量
    /// </summary>
    public double Qty { get; set; }

    /// <summary>
    /// 开票金额
    /// </summary>
    public decimal Money { get; set; }

    /// <summary>
    /// 创建时间
    /// </summary>
    public DateTime CreatedOn { get; set; }

    /// <summary>
    /// 标题1(可空)
    /// </summary>
    public string? Title1 { get; set; }

    /// <summary>
    /// 标题2(可空)
    /// </summary>
    public string? Title2 { get; set; }

    /// <summary>
    /// 标题3(可空)
    /// </summary>
    public string? Title3 { get; set; }

    /// <summary>
    /// 对账明细
    /// </summary>
    public List<StatementItemBillDto> StatementItems { get; set; } = [];

    /// <summary>
    /// 对账单号: 公司代码-年月
    /// </summary>
    /// <returns>对账单号</returns>
    public string GetStatementNumber()
    {
        return CompanyCode + "-" + CreatedOn.ToString("yyMM");
    }

    /// <summary>
    /// 当前月时间区间文本
    /// </summary>
    /// <returns>首日 ~ 末日</returns>
    public string GetCurrentDateOfMonth()
    {
        DateTime firstDayOfMonth = new(CreatedOn.Year, CreatedOn.Month, 1);
        DateTime lastDayOfMonth = firstDayOfMonth.AddMonths(1).AddDays(-1);
        return firstDayOfMonth.ToString("d-M-yyyy") + " ~ " + lastDayOfMonth.ToString("d-M-yyyy");
    }
}
