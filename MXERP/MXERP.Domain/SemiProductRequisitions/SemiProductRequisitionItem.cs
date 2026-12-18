using MXERP.Domain.Common.ValueObjects;
using Snow.Domain.Entities;
using Snow.Exceptions;

namespace MXERP.Domain.SemiProductRequisitions;

/// <summary>
/// 半成品备货申请明细行(按销售代码聚合), 规格行(毛料代码/直径/面弯/Add/眼型/供应商/预估数量/备货数量/单价)在 <see cref="SemiProductRequisitionItemSku"/>。
/// </summary>
public class SemiProductRequisitionItem : DeletionAuditedEntity
{
    /// <summary>
    /// 半成品备货申请Id
    /// </summary>
    public long SemiProductRequisitionId { get; private set; }

    /// <summary>
    /// 销售代码(手填)
    /// </summary>
    public string SalesCode { get; private set; } = string.Empty;

    /// <summary>
    /// 申请数量
    /// </summary>
    public double Qty { get; private set; }

    /// <summary>
    /// 预估数量(自销售预估带出的参考值)
    /// </summary>
    public double ForecastQty { get; private set; }

    /// <summary>
    /// 规格行列表
    /// </summary>
    private readonly List<SemiProductRequisitionItemSku> _skus = new List<SemiProductRequisitionItemSku>();

    /// <summary>
    /// 规格行
    /// </summary>
    public IReadOnlyCollection<SemiProductRequisitionItemSku> Skus
    {
        get { return _skus.AsReadOnly(); }
    }

    /// <summary>
    /// 构造器(供 EF 使用)
    /// </summary>
    protected SemiProductRequisitionItem()
    {
    }

    /// <summary>
    /// 业务创建入口
    /// </summary>
    internal SemiProductRequisitionItem(
        string salesCode,
        double forecastQty)
    {
        SalesCode = salesCode;
        ForecastQty = forecastQty;
    }

    /// <summary>
    /// 修改明细行
    /// </summary>
    internal void Modify(string salesCode, double forecastQty)
    {
        SalesCode = salesCode;
        ForecastQty = forecastQty;
    }

    /// <summary>
    /// 添加规格行
    /// </summary>
    internal void AddSku(
        string spuCode,
        string? spuDescription,
        long supplierId,
        string? eyeType,
        int diameter,
        int @base,
        int add,
        double qty,
        decimal price)
    {
        SpecAttributeVO specAttributes = SpecAttributeVO.CreateSemiProduct(eyeType, diameter, @base, add);
        bool exists = _skus.Any(x => !x.IsDeleted
            && x.SpuCode == spuCode
            && x.SpecAttributes?.ToSignature() == specAttributes.ToSignature());
        if (exists)
        {
            throw new UserFriendlyException($"毛料代码 {spuCode} 规格 {specAttributes.ToSignature()} 已存在!");
        }

        _skus.Add(new SemiProductRequisitionItemSku(spuCode, spuDescription, supplierId, specAttributes, qty, price));

        UpdateQty();
    }

    /// <summary>
    /// 修改规格行
    /// </summary>
    internal void ModifySku(
        long skuId,
        string spuCode,
        string? spuDescription,
        long supplierId,
        SpecAttributeVO? specAttributes,
        double qty,
        decimal price)
    {
        SemiProductRequisitionItemSku? sku = _skus.FirstOrDefault(x => x.Id == skuId && !x.IsDeleted);
        if (sku is null)
        {
            throw new UserFriendlyException($"规格行{skuId}不存在!");
        }

        sku.Modify(spuCode, spuDescription, supplierId, specAttributes, qty, price);
        UpdateQty();
    }

    /// <summary>
    /// 删除规格行
    /// </summary>
    internal void DeleteSku(long skuId)
    {
        SemiProductRequisitionItemSku? sku = _skus.FirstOrDefault(x => x.Id == skuId && !x.IsDeleted);
        if (sku is null)
        {
            return;
        }

        sku.Delete();
        UpdateQty();
    }

    /// <summary>
    /// 删除全部规格行(逻辑删除)
    /// </summary>
    internal void RemoveAllSkus()
    {
        foreach (SemiProductRequisitionItemSku sku in _skus.Where(x => !x.IsDeleted))
        {
            sku.Delete();
        }
    }

    /// <summary>
    /// 重新汇总申请数量(未删除规格行的申请数量合计)
    /// </summary>
    private void UpdateQty()
    {
        Qty = _skus.Where(x => !x.IsDeleted).Sum(x => x.Qty);
    }
}
