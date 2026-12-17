using MXERP.Domain.AuditLogs;
using MXERP.Domain.Common.Aggregates;
using MXERP.Domain.Common.Enums;
using MXERP.Domain.SerialNumbers;
using Snow.Exceptions;

namespace MXERP.Domain.SemiProductRequisitions;

/// <summary>
/// 半成品采购申请(对应 Excel SF Requisition 表单, Application Number 引用销售预测)。
/// <para>半成品明细行(半成品代码/直径/基弧/供应商/预测数量/申请编号/单价)在 <see cref="SemiProductRequisitionItem"/>。</para>
/// </summary>
public class SemiProductRequisition : OrderAggregateRoot
{
    /// <summary>
    /// 销售预测Id
    /// </summary>
    public long SalesForecastId { get; private set; }

    /// <summary>
    /// 客户Id(自销售预测带出, 快照)
    /// </summary>
    public long CustomerId { get; private set; }

    /// <summary>
    /// 申请人
    /// </summary>
    public string Applicant { get; private set; } = string.Empty;

    /// <summary>
    /// 申请区域/部门
    /// </summary>
    public string ApplicationRegion { get; private set; } = string.Empty;

    /// <summary>
    /// 申请时间
    /// </summary>
    public DateTime ApplicationTime { get; private set; }

    /// <summary>
    /// 存货地区: POI/COL/TOL/ALM/BOL/VOL
    /// </summary>
    public string StorageRegion { get; private set; } = string.Empty;

    /// <summary>
    /// 交货时间
    /// </summary>
    public DateTime DeliveryTime { get; private set; }

    /// <summary>
    /// 申请原因(可空)
    /// </summary>
    public string? ApplicationReason { get; private set; }

    /// <summary>
    /// 备注(可空)
    /// </summary>
    public string? Remark { get; private set; }

    /// <summary>
    /// 状态
    /// </summary>
    public string Status { get; private set; } = nameof(SemiProductRequisitionStatusEnum.Pending);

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
        string number,
        long salesForecastId,
        long customerId,
        string applicant,
        string applicationRegion,
        DateTime applicationTime,
        string storageRegion,
        DateTime deliveryTime,
        string? applicationReason,
        string? remark
    )
        : base(number)
    {
        _semiProductRequisitionItems = new List<SemiProductRequisitionItem>();
        SalesForecastId = salesForecastId;
        CustomerId = customerId;
        Applicant = applicant;
        ApplicationRegion = applicationRegion;
        ApplicationTime = applicationTime;
        StorageRegion = string.IsNullOrWhiteSpace(storageRegion)
            ? string.Empty
            : storageRegion.ToEnumName<StorageRegionEnum>("存货地区");
        DeliveryTime = deliveryTime;
        ApplicationReason = applicationReason;
        Remark = remark;
    }

    /// <summary>
    /// 修改表头(仅待提交)
    /// </summary>
    public void Update(
        long salesForecastId,
        long customerId,
        string applicant,
        string applicationRegion,
        DateTime applicationTime,
        string storageRegion,
        DateTime deliveryTime,
        string? applicationReason,
        string? remark
    )
    {
        EnsurePending();
        SalesForecastId = salesForecastId;
        CustomerId = customerId;
        Applicant = applicant;
        ApplicationRegion = applicationRegion;
        ApplicationTime = applicationTime;
        StorageRegion = string.IsNullOrWhiteSpace(storageRegion)
            ? string.Empty
            : storageRegion.ToEnumName<StorageRegionEnum>("存货地区");
        DeliveryTime = deliveryTime;
        ApplicationReason = applicationReason;
        Remark = remark;
    }

    /// <summary>
    /// 添加明细行(按销售代码聚合, 同一单内销售代码不可重复)
    /// </summary>
    public SemiProductRequisitionItem AddItem(string salesCode, double forecast)
    {
        if (
            _semiProductRequisitionItems.Any(x =>
                !x.IsDeleted && x.SalesCode == salesCode
            )
        )
        {
            throw new UserFriendlyException($"销售代码 {salesCode} 已存在!");
        }

        var item = new SemiProductRequisitionItem(Id, salesCode, forecast);
        _semiProductRequisitionItems.Add(item);
        return item;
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
    }

    /// <summary>
    /// 提交
    /// </summary>
    public void Commit()
    {
        EnsurePending();
        Status = nameof(SemiProductRequisitionStatusEnum.Submitted);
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
