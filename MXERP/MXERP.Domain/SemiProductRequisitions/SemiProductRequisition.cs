using MXERP.Domain.AuditLogs;
using MXERP.Domain.Common.Aggregates;
using MXERP.Domain.Common.Enums;
using MXERP.Domain.Common.ValueObjects;
using MXERP.Domain.SerialNumbers;
using Snow.Exceptions;

namespace MXERP.Domain.SemiProductRequisitions;

/// <summary>
/// 半成品采购申请(对应 Excel SF Requisition 表单, Application Number 引用销售预估)。
/// <para>半成品明细行(半成品代码/直径/基弧/供应商/预估数量/申请编号/单价)在 <see cref="SemiProductRequisitionItem"/>。</para>
/// </summary>
public class SemiProductRequisition : OrderAggregateRoot
{
    /// <summary>
    /// 销售预估Id
    /// </summary>
    public long SalesForecastId { get; private set; }

    /// <summary>
    /// 销售预估单号
    /// </summary>
    public string? SalesForecastNumber { get; private set; }

    /// <summary>
    /// 客户组Id(自销售预估带出, 快照)
    /// </summary>
    public long CustomerId { get; private set; }

    /// <summary>
    /// 存货地区: POI/COL/TOL/ALM/BOL/VOL
    /// </summary>
    public string StorageRegion { get; private set; } = string.Empty;

    /// <summary>
    /// 交货时间
    /// </summary>
    public DateTime DeliveryTime { get; private set; }

    /// <summary>
    /// 申请数量
    /// </summary>
    public double Qty { get; private set; }

    /// <summary>
    /// 预估数量
    /// </summary>
    public double ForecastQty { get; private set; }

    /// <summary>
    /// 状态
    /// </summary>
    public string Status { get; private set; } = nameof(SemiProductRequisitionStatusEnum.Pending);

    /// <summary>
    /// 申请原因(可空)
    /// </summary>
    public string? ApplicationReason { get; private set; }

    /// <summary>
    /// 备注(可空)
    /// </summary>
    public string? Remark { get; private set; }

    /// <summary>
    /// 申请部门
    /// </summary>
    public long ApplicationDepartmentId { get; private set; }

    /// <summary>
    /// 申请人Id
    /// </summary>
    public long ApplicantId { get; private set; }

    /// <summary>
    /// 申请人
    /// </summary>
    public string Applicant { get; private set; } = string.Empty;

    /// <summary>
    /// 申请时间
    /// </summary>
    public DateTime ApplicationTime { get; private set; }

    /// <summary>
    /// 半成品明细列表
    /// </summary>
    private readonly List<SemiProductRequisitionItem> _semiProductRequisitionItems;

    /// <summary>
    /// 半成品明细
    /// </summary>
    public IReadOnlyCollection<SemiProductRequisitionItem> SemiProductRequisitionItems
    {
        get { return _semiProductRequisitionItems.AsReadOnly(); }
    }

    /// <summary>
    /// 构造器(供 EF 使用)
    /// </summary>
    protected SemiProductRequisition()
    {
        _semiProductRequisitionItems = new List<SemiProductRequisitionItem>();
    }

    /// <summary>
    /// 业务创建入口(明细工厂随后补)
    /// </summary>
    public SemiProductRequisition(
        long salesForecastId,
        string? salesForecastNumber,
        long customerId,
        string storageRegion,
        DateTime deliveryTime,
        string? applicationReason,
        string? remark,
        long applicationDepartmentId,
        long applicantId,
        string applicant,
        DateTime applicationTime
    )
    {
        _semiProductRequisitionItems = new List<SemiProductRequisitionItem>();
        SalesForecastId = salesForecastId;
        SalesForecastNumber = salesForecastNumber;
        CustomerId = customerId;
        StorageRegion = string.IsNullOrWhiteSpace(storageRegion)
            ? string.Empty
            : storageRegion.ToEnumName<StorageRegionEnum>("存货地区");
        DeliveryTime = deliveryTime;
        ApplicationReason = applicationReason;
        Remark = remark;
        ApplicationDepartmentId = applicationDepartmentId;
        ApplicantId = applicantId;
        Applicant = applicant;
        ApplicationTime = applicationTime;
    }

    /// <summary>
    /// 修改表头(仅待提交)
    /// </summary>
    public void Update(
        long salesForecastId,
        string? salesForecastNumber,
        long customerId,
        string storageRegion,
        DateTime deliveryTime,
        string? applicationReason,
        string? remark,
        long applicationDepartmentId,
        long applicantId,
        string applicant,
        DateTime applicationTime
    )
    {
        EnsurePending();
        SalesForecastId = salesForecastId;
        SalesForecastNumber = salesForecastNumber;
        CustomerId = customerId;
        StorageRegion = string.IsNullOrWhiteSpace(storageRegion)
            ? string.Empty
            : storageRegion.ToEnumName<StorageRegionEnum>("存货地区");
        DeliveryTime = deliveryTime;
        ApplicationReason = applicationReason;
        Remark = remark;
        ApplicationDepartmentId = applicationDepartmentId;
        ApplicantId = applicantId;
        Applicant = applicant;
        ApplicationTime = applicationTime;
    }

    /// <summary>
    /// 添加明细行(按销售代码聚合, 同一单内销售代码不可重复)
    /// </summary>
    public SemiProductRequisitionItem AddItem(string salesCode, double forecastQty)
    {
        if (
            _semiProductRequisitionItems.Any(x =>
                !x.IsDeleted && x.SalesCode == salesCode
            )
        )
        {
            throw new UserFriendlyException($"销售代码 {salesCode} 已存在!");
        }

        var item = new SemiProductRequisitionItem(salesCode, forecastQty);
        _semiProductRequisitionItems.Add(item);
        UpdateQty();
        return item;
    }

    /// <summary>
    /// 修改明细行
    /// </summary>
    public void ModifyItem(long itemId, string salesCode, double forecastQty)
    {
        SemiProductRequisitionItem? item = _semiProductRequisitionItems.FirstOrDefault(x => x.Id == itemId && !x.IsDeleted);
        if (item == null)
        {
            throw new UserFriendlyException($"半成品备货申请{Number}明细行{itemId}不存在!");
        }

        item.Modify(salesCode, forecastQty);
        UpdateQty();
    }

    /// <summary>
    /// 删除明细行(逻辑删除)
    /// </summary>
    public void DeleteItem(long itemId)
    {
        SemiProductRequisitionItem? item = _semiProductRequisitionItems.FirstOrDefault(x => x.Id == itemId && !x.IsDeleted);
        if (item == null)
        {
            return;
        }

        item.Delete();
        UpdateQty();
    }

    /// <summary>
    /// 添加规格行
    /// </summary>
    public void AddSku(
        string salesCode,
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
        SemiProductRequisitionItem item = GetItem(salesCode);
        item.AddSku(spuCode, spuDescription, supplierId, eyeType, diameter, @base, add, qty, price);
        UpdateQty();
    }

    /// <summary>
    /// 修改规格行
    /// </summary>
    public void ModifySku(
        string salesCode,
        long skuId,
        string spuCode,
        string? spuDescription,
        long supplierId,
        SpecAttributeVO? specAttributes,
        double qty,
        decimal price)
    {
        SemiProductRequisitionItem item = GetItem(salesCode);
        item.ModifySku(skuId, spuCode, spuDescription, supplierId, specAttributes, qty, price);
        UpdateQty();
    }

    /// <summary>
    /// 删除规格行
    /// </summary>
    public void DeleteSku(string salesCode, long skuId)
    {
        SemiProductRequisitionItem item = GetItem(salesCode);
        item.DeleteSku(skuId);
        UpdateQty();
    }

    /// <summary>
    /// 删除全部规格行(逻辑删除)
    /// </summary>
    public void RemoveAllSkus(string salesCode)
    {
        SemiProductRequisitionItem item = GetItem(salesCode);
        item.RemoveAllSkus();
        UpdateQty();
    }

    /// <summary>
    /// 按销售代码查找明细行
    /// </summary>
    private SemiProductRequisitionItem GetItem(string salesCode)
    {
        return _semiProductRequisitionItems.FirstOrDefault(x => !x.IsDeleted && x.SalesCode == salesCode)
            ?? throw new UserFriendlyException($"销售代码 {salesCode} 不存在!");
    }

    /// <summary>
    /// 删除全部明细行(逻辑删除, 同时删除其规格行)
    /// </summary>
    public void RemoveAllItems()
    {
        foreach (
            SemiProductRequisitionItem item in _semiProductRequisitionItems.Where(x => !x.IsDeleted)
        )
        {
            item.RemoveAllSkus();
            item.Delete();
        }

        UpdateQty();
    }

    /// <summary>
    /// 更新申请数量与预估数量
    /// </summary>
    private void UpdateQty()
    {
        Qty = _semiProductRequisitionItems.Where(x => !x.IsDeleted).Sum(x => x.Qty);
        ForecastQty = _semiProductRequisitionItems.Where(x => !x.IsDeleted).Sum(x => x.ForecastQty);
    }

    /// <summary>
    /// 提交
    /// </summary>
    public void Commit()
    {
        EnsurePending();
        Status = nameof(SemiProductRequisitionStatusEnum.PendingApproval);
        Audit(nameof(AuditActionEnum.Commit));
    }

    /// <summary>
    /// 取消
    /// </summary>
    public void Cancel()
    {
        EnsurePending();
        Status = nameof(SemiProductRequisitionStatusEnum.Canceled);
        Audit(nameof(AuditActionEnum.Cancel));
    }

    /// <inheritdoc />
    public override string GetSerialNumberType()
    {
        return nameof(SerialNumberTypeEnum.SemiProductRequisition);
    }

    /// <summary>
    /// 仅允许待提交状态修改
    /// </summary>
    private void EnsurePending()
    {
        if (Status != nameof(SemiProductRequisitionStatusEnum.Pending))
        {
            throw new UserFriendlyException("只有待提交的半成品备货申请才能修改!");
        }
    }
}
