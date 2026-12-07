using MXERP.Domain.AuditLogs;
using MXERP.Domain.Common.Aggregates;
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
    /// 存储区域: POI/COL/TOL/ALM/BOL/VOL
    /// </summary>
    public string StorageRegion { get; private set; } = string.Empty;

    /// <summary>
    /// 要求交货日期
    /// </summary>
    public DateTime RequestDeliveryDate { get; private set; }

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
        string storageRegion,
        DateTime requestDeliveryDate,
        string? applicationReason,
        string? remark)
        : base(number)
    {
        _semiProductRequisitionItems = new List<SemiProductRequisitionItem>();
        SalesForecastId = salesForecastId;
        CustomerId = customerId;
        Applicant = applicant;
        ApplicationRegion = applicationRegion;
        StorageRegion = storageRegion;
        RequestDeliveryDate = requestDeliveryDate;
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
        string storageRegion,
        DateTime requestDeliveryDate,
        string? applicationReason,
        string? remark)
    {
        EnsurePending();
        SalesForecastId = salesForecastId;
        CustomerId = customerId;
        Applicant = applicant;
        ApplicationRegion = applicationRegion;
        StorageRegion = storageRegion;
        RequestDeliveryDate = requestDeliveryDate;
        ApplicationReason = applicationReason;
        Remark = remark;
    }

    /// <summary>
    /// 添加明细行
    /// </summary>
    public void AddItem(
        string semiFinishCode,
        int diameter,
        int @base,
        long supplierId,
        double forecast,
        string requisitionNumber,
        decimal price)
    {
        _semiProductRequisitionItems.Add(new SemiProductRequisitionItem(
            Id,
            semiFinishCode,
            diameter,
            @base,
            supplierId,
            forecast,
            requisitionNumber,
            price));
    }

    /// <summary>
    /// 删除全部明细行(逻辑删除)
    /// </summary>
    public void RemoveAllItems()
    {
        foreach (SemiProductRequisitionItem item in _semiProductRequisitionItems.Where(x => !x.IsDeleted))
        {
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

    /// <summary>
    /// 仅允许待提交状态修改
    /// </summary>
    private void EnsurePending()
    {
        if (Status != nameof(SemiProductRequisitionStatusEnum.Pending))
        {
            throw new BusinessException("只有待提交的半成品申请才能修改!");
        }
    }

    /// <inheritdoc />
    public override string GetSerialNumberType()
    {
        return nameof(SerialNumberTypeEnum.SemiProductRequisition);
    }
}
