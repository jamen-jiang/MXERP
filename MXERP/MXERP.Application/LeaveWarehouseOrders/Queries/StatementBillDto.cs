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
    /// 客户组Id
    /// </summary>
    public long CustomerGroupId { get; set; }

    /// <summary>
    /// 客户组代码
    /// </summary>
    public string CustomerGroupCode { get; set; } = string.Empty;

    /// <summary>
    /// 客户组名称
    /// </summary>
    public string CustomerGroupName { get; set; } = string.Empty;

    /// <summary>
    /// 客户组地址(可空)
    /// </summary>
    public string? CustomerGroupAddress { get; set; }

    /// <summary>
    /// 客户组付款方式(可空)
    /// </summary>
    public string? CustomerGroupPayMode { get; set; }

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
    public DateTime CreationTime { get; set; }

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
    /// 对账单号: 客户组代码-年月
    /// </summary>
    public string StatementNumber =>
        CustomerGroupCode + "-" + CreationTime.ToString("yyMM");

    /// <summary>
    /// 当前月时间区间文本
    /// </summary>
    public string CurrentDateOfMonth
    {
        get
        {
            var firstDayOfMonth = new DateTime(CreationTime.Year, CreationTime.Month, 1);
            DateTime lastDayOfMonth = firstDayOfMonth.AddMonths(1).AddDays(-1);
            return firstDayOfMonth.ToString("d-M-yyyy") + " ~ " + lastDayOfMonth.ToString("d-M-yyyy");
        }
    }
}
