using MXERP.Domain.AuditLogs;
using MXERP.Domain.Common.Aggregates;
using MXERP.Domain.SerialNumbers;
using Snow.Exceptions;

namespace MXERP.Domain.EndProductRequisitions;

/// <summary>
/// 成品备货申请(对应 Excel Stock Requisition 表单)
/// </summary>
public class EndProductRequisition : OrderAggregateRoot
{
    /// <summary>
    /// 申请部门
    /// </summary>
    public string ApplicationDepartment { get; private set; } = string.Empty;

    /// <summary>
    /// 客户Id
    /// </summary>
    public long CustomerId { get; private set; }

    /// <summary>
    /// 申请人
    /// </summary>
    public string Applicant { get; private set; } = string.Empty;

    /// <summary>
    /// 存储区域: POI/COL/TOL/ALM/BOL/VOL
    /// </summary>
    public string StorageRegion { get; private set; } = string.Empty;

    /// <summary>
    /// 申请原因
    /// </summary>
    public string ApplicationReason { get; private set; } = string.Empty;

    /// <summary>
    /// 包装要求
    /// </summary>
    public string Package { get; private set; } = string.Empty;

    /// <summary>
    /// 打嘪要求
    /// </summary>
    public string Engraving { get; private set; } = string.Empty;

    /// <summary>
    /// 要求交货日期
    /// </summary>
    public DateTime RequestDeliveryDate { get; private set; }

    /// <summary>
    /// 上市日期
    /// </summary>
    public DateTime LaunchDate { get; private set; }

    /// <summary>
    /// 备注(可空)
    /// </summary>
    public string? Remark { get; private set; }

    /// <summary>
    /// 状态
    /// </summary>
    public string Status { get; private set; } = nameof(EndProductRequisitionStatusEnum.Pending);

    /// <summary>
    /// 明细行列表
    /// </summary>
    private readonly List<EndProductRequisitionItem> _endProductRequisitionItems;

    /// <summary>
    /// 明细行
    /// </summary>
    public IReadOnlyCollection<EndProductRequisitionItem> EndProductRequisitionItems
    {
        get { return _endProductRequisitionItems.AsReadOnly(); }
    }

    /// <summary>
    /// 构造器(供 EF 使用)
    /// </summary>
    protected EndProductRequisition()
    {
        _endProductRequisitionItems = new List<EndProductRequisitionItem>();
    }

    /// <summary>
    /// 业务创建入口(明细校验与工厂随后补)
    /// </summary>
    public EndProductRequisition(
        string number,
        string applicationDepartment,
        long customerId,
        string applicant,
        string storageRegion,
        string applicationReason,
        string package,
        string engraving,
        DateTime requestDeliveryDate,
        DateTime launchDate,
        string? remark)
        : base(number)
    {
        _endProductRequisitionItems = new List<EndProductRequisitionItem>();
        ApplicationDepartment = applicationDepartment;
        CustomerId = customerId;
        Applicant = applicant;
        StorageRegion = storageRegion;
        ApplicationReason = applicationReason;
        Package = package;
        Engraving = engraving;
        RequestDeliveryDate = requestDeliveryDate;
        LaunchDate = launchDate;
        Remark = remark;
    }

    /// <summary>
    /// 修改表头(仅待提交)
    /// </summary>
    public void Update(
        string applicationDepartment,
        long customerId,
        string applicant,
        string storageRegion,
        string applicationReason,
        string package,
        string engraving,
        DateTime requestDeliveryDate,
        DateTime launchDate,
        string? remark)
    {
        EnsurePending();
        ApplicationDepartment = applicationDepartment;
        CustomerId = customerId;
        Applicant = applicant;
        StorageRegion = storageRegion;
        ApplicationReason = applicationReason;
        Package = package;
        Engraving = engraving;
        RequestDeliveryDate = requestDeliveryDate;
        LaunchDate = launchDate;
        Remark = remark;
    }

    /// <summary>
    /// 添加明细行
    /// </summary>
    public void AddItem(
        string spuCode,
        string description,
        double month1Qty,
        double month2Qty,
        double month3Qty,
        double month4Qty,
        double month5Qty,
        double month6Qty,
        decimal price,
        int minSph,
        int maxSph,
        int minCyl,
        int maxCyl)
    {
        _endProductRequisitionItems.Add(new EndProductRequisitionItem(
            Id,
            spuCode,
            description,
            month1Qty,
            month2Qty,
            month3Qty,
            month4Qty,
            month5Qty,
            month6Qty,
            price,
            minSph,
            maxSph,
            minCyl,
            maxCyl));
    }

    /// <summary>
    /// 删除全部明细行(逻辑删除)
    /// </summary>
    public void RemoveAllItems()
    {
        foreach (EndProductRequisitionItem item in _endProductRequisitionItems.Where(x => !x.IsDeleted))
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
        Status = nameof(EndProductRequisitionStatusEnum.Submitted);
        Audit(nameof(AuditActionEnum.Commit));
    }

    /// <summary>
    /// 取消
    /// </summary>
    public void Cancel()
    {
        EnsurePending();
        Status = nameof(EndProductRequisitionStatusEnum.Canceled);
        Audit(nameof(AuditActionEnum.Cancel));
    }

    /// <inheritdoc />
    public override string GetSerialNumberType()
    {
        return nameof(SerialNumberTypeEnum.EndProductRequisition);
    }

    /// <summary>
    /// 仅允许待提交状态修改
    /// </summary>
    private void EnsurePending()
    {
        if (Status != nameof(EndProductRequisitionStatusEnum.Pending))
        {
            throw new UserFriendlyException("只有待提交的成品备货申请才能修改!");
        }
    }
}
