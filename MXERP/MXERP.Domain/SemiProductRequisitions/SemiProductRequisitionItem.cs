using MXERP.Domain.Common.ValueObjects;
using Snow.Domain.Entities;
using Snow.Exceptions;

namespace MXERP.Domain.SemiProductRequisitions;

/// <summary>
/// 半成品备货申请明细行(按销售代码聚合), 规格行(毛料代码/直径/面弯/Add/眼型/供应商/预测数量/备货数量/单价)在 <see cref="SemiProductRequisitionItemSku"/>。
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
    /// 预测数量(自销售预测带出的参考值)
    /// </summary>
    public double Forecast { get; private set; }

    /// <summary>
    /// 规格行列表
    /// </summary>
    private readonly List<SemiProductRequisitionItemSku> _skus;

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
        _skus = new List<SemiProductRequisitionItemSku>();
    }

    /// <summary>
    /// 业务创建入口
    /// </summary>
    internal SemiProductRequisitionItem(
        long semiProductRequisitionId,
        string salesCode,
        double forecast)
    {
        _skus = new List<SemiProductRequisitionItemSku>();
        SemiProductRequisitionId = semiProductRequisitionId;
        SalesCode = salesCode;
        Forecast = forecast;
    }

    /// <summary>
    /// 添加规格行
    /// </summary>
    public void AddSku(
        string spuCode,
        string? eyeType,
        int diameter,
        int @base,
        int add,
        long supplierId,
        double forecast,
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

        _skus.Add(new SemiProductRequisitionItemSku(Id, spuCode, specAttributes, supplierId, forecast, price));
    }

    /// <summary>
    /// 删除全部规格行(逻辑删除)
    /// </summary>
    public void RemoveAllSkus()
    {
        foreach (SemiProductRequisitionItemSku sku in _skus.Where(x => !x.IsDeleted))
        {
            sku.Delete();
        }
    }
}
