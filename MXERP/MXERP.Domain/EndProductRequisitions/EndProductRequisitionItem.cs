using Snow.Domain.Entities;

namespace MXERP.Domain.EndProductRequisitions;

/// <summary>
/// 成品备货申请明细行(对应 Excel Stock Requisition 表单的镜片明细网格, 一单可多行)。
/// </summary>
public class EndProductRequisitionItem : DeletionAuditedEntity
{
    /// <summary>
    /// 成品备货申请Id
    /// </summary>
    public long EndProductRequisitionId { get; private set; }

    /// <summary>
    /// SPU代码
    /// </summary>
    public string SpuCode { get; private set; } = string.Empty;

    /// <summary>
    /// 镜片描述
    /// </summary>
    public string SpuDescription { get; private set; } = string.Empty;

    /// <summary>
    /// 最小SPH
    /// </summary>
    public int MinSph { get; private set; }

    /// <summary>
    /// 最大SPH
    /// </summary>
    public int MaxSph { get; private set; }

    /// <summary>
    /// 最小CYL
    /// </summary>
    public int MinCyl { get; private set; }

    /// <summary>
    /// 最大CYL
    /// </summary>
    public int MaxCyl { get; private set; }

    /// <summary>
    /// 第1个月数量
    /// </summary>
    public double Month1Qty { get; private set; }

    /// <summary>
    /// 第2个月数量
    /// </summary>
    public double Month2Qty { get; private set; }

    /// <summary>
    /// 第3个月数量
    /// </summary>
    public double Month3Qty { get; private set; }

    /// <summary>
    /// 第4个月数量
    /// </summary>
    public double Month4Qty { get; private set; }

    /// <summary>
    /// 第5个月数量
    /// </summary>
    public double Month5Qty { get; private set; }

    /// <summary>
    /// 第6个月数量
    /// </summary>
    public double Month6Qty { get; private set; }

    /// <summary>
    /// 6个月合计(自动汇总, 不落库)
    /// </summary>
    public double TotalQty
    {
        get
        {
            return Month1Qty + Month2Qty + Month3Qty + Month4Qty + Month5Qty + Month6Qty;
        }
    }

    /// <summary>
    /// 单价(USD)
    /// </summary>
    public decimal Price { get; private set; }

    /// <summary>
    /// 构造器(供 EF 使用)
    /// </summary>
    protected EndProductRequisitionItem()
    {
    }

    /// <summary>
    /// 业务创建入口
    /// </summary>
    internal EndProductRequisitionItem(
        long endProductRequisitionId,
        string spuCode,
        string spuDescription,
        int minSph,
        int maxSph,
        int minCyl,
        int maxCyl,
        double month1Qty,
        double month2Qty,
        double month3Qty,
        double month4Qty,
        double month5Qty,
        double month6Qty,
        decimal price)
    {
        EndProductRequisitionId = endProductRequisitionId;
        SpuCode = spuCode;
        SpuDescription = spuDescription;
        MinSph = minSph;
        MaxSph = maxSph;
        MinCyl = minCyl;
        MaxCyl = maxCyl;
        Month1Qty = month1Qty;
        Month2Qty = month2Qty;
        Month3Qty = month3Qty;
        Month4Qty = month4Qty;
        Month5Qty = month5Qty;
        Month6Qty = month6Qty;
        Price = price;
    }

    /// <summary>
    /// 修改明细行
    /// </summary>
    internal void Modify(
        string spuCode,
        string spuDescription,
        int minSph,
        int maxSph,
        int minCyl,
        int maxCyl,
        double month1Qty,
        double month2Qty,
        double month3Qty,
        double month4Qty,
        double month5Qty,
        double month6Qty,
        decimal price)
    {
        SpuCode = spuCode;
        SpuDescription = spuDescription;
        MinSph = minSph;
        MaxSph = maxSph;
        MinCyl = minCyl;
        MaxCyl = maxCyl;
        Month1Qty = month1Qty;
        Month2Qty = month2Qty;
        Month3Qty = month3Qty;
        Month4Qty = month4Qty;
        Month5Qty = month5Qty;
        Month6Qty = month6Qty;
        Price = price;
    }
}
