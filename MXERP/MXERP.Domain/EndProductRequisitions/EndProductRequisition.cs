using MXERP.Domain.AuditLogs;
using MXERP.Domain.Common.Aggregates;
using MXERP.Domain.Common.Enums;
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
    public long DepartmentId { get; private set; }

    /// <summary>
    /// 客户组Id
    /// </summary>
    public long CustomerId { get; private set; }

    /// <summary>
    /// 存货地区: KT/TP/KS/TC/HKOP/SMD/AOS/AOT/AOM/AOV/ALM/COL/BOL/VOL/POI
    /// </summary>
    public string StorageRegion { get; private set; } = string.Empty;

    /// <summary>
    /// 包装要求
    /// </summary>
    public string Package { get; private set; } = string.Empty;

    /// <summary>
    /// 打嘪要求
    /// </summary>
    public string Engraving { get; private set; } = string.Empty;

    /// <summary>
    /// 交货时间
    /// </summary>
    public DateTime DeliveryTime { get; private set; }

    /// <summary>
    /// 销售时间
    /// </summary>
    public DateTime LaunchTime { get; private set; }

    /// <summary>
    /// 总数量
    /// </summary>
    public double TotalQty { get; private set; }

    /// <summary>
    /// 状态
    /// </summary>
    public string Status { get; private set; } = nameof(EndProductRequisitionStatusEnum.Pending);

    /// <summary>
    /// 申请原因
    /// </summary>
    public string ApplicationReason { get; private set; } = string.Empty;

    /// <summary>
    /// 备注(可空)
    /// </summary>
    public string? Remark { get; private set; }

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
    internal EndProductRequisition(
        long departmentId,
        long customerId,
        string storageRegion,
        string applicationReason,
        string package,
        string engraving,
        DateTime deliveryTime,
        DateTime launchTime,
        string? remark)
    {
        _endProductRequisitionItems = new List<EndProductRequisitionItem>();
        DepartmentId = departmentId;
        CustomerId = customerId;
        StorageRegion = string.IsNullOrWhiteSpace(storageRegion)
            ? string.Empty
            : storageRegion.ToEnumName<EndProductRequisitionStorageRegionEnum>("存货地区");
        ApplicationReason = applicationReason;
        Package = string.IsNullOrWhiteSpace(package)
            ? string.Empty
            : package.ToEnumName<EndProductRequisitionPackageEnum>("包装要求");
        Engraving = string.IsNullOrWhiteSpace(engraving)
            ? string.Empty
            : engraving.ToEnumName<EndProductRequisitionEngravingEnum>("打嘪要求");
        DeliveryTime = deliveryTime;
        LaunchTime = launchTime;
        Remark = remark;
    }

    /// <summary>
    /// 修改表头(仅待提交)
    /// </summary>
    public void Update(
        long departmentId,
        long customerId,
        string storageRegion,
        string applicationReason,
        string package,
        string engraving,
        DateTime deliveryTime,
        DateTime launchTime,
        string? remark)
    {
        EnsurePending();
        DepartmentId = departmentId;
        CustomerId = customerId;
        StorageRegion = string.IsNullOrWhiteSpace(storageRegion)
            ? string.Empty
            : storageRegion.ToEnumName<EndProductRequisitionStorageRegionEnum>("存货地区");
        ApplicationReason = applicationReason;
        Package = string.IsNullOrWhiteSpace(package)
            ? string.Empty
            : package.ToEnumName<EndProductRequisitionPackageEnum>("包装要求");
        Engraving = string.IsNullOrWhiteSpace(engraving)
            ? string.Empty
            : engraving.ToEnumName<EndProductRequisitionEngravingEnum>("打嘪要求");
        DeliveryTime = deliveryTime;
        LaunchTime = launchTime;
        Remark = remark;
    }

    /// <summary>
    /// 添加明细行
    /// </summary>
    public void AddItem(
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
        _endProductRequisitionItems.Add(new EndProductRequisitionItem(
            Id,
            spuCode,
            spuDescription,
            minSph,
            maxSph,
            minCyl,
            maxCyl,
            month1Qty,
            month2Qty,
            month3Qty,
            month4Qty,
            month5Qty,
            month6Qty,
            price));

        UpdateTotalQty();
    }

    /// <summary>
    /// 修改明细行
    /// </summary>
    /// <param name="itemId">明细行Id</param>
    /// <param name="spuCode">SPU代码</param>
    /// <param name="spuDescription">SPU描述</param>
    /// <param name="minSph">最小SPH</param>
    /// <param name="maxSph">最大SPH</param>
    /// <param name="minCyl">最小CYL</param>
    /// <param name="maxCyl">最大CYL</param>
    /// <param name="month1Qty">第1个月数量</param>
    /// <param name="month2Qty">第2个月数量</param>
    /// <param name="month3Qty">第3个月数量</param>
    /// <param name="month4Qty">第4个月数量</param>
    /// <param name="month5Qty">第5个月数量</param>
    /// <param name="month6Qty">第6个月数量</param>
    /// <param name="price">单价</param>
    public void ModifyItem(
        long itemId,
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
        EndProductRequisitionItem? item = _endProductRequisitionItems.FirstOrDefault(x => x.Id == itemId && !x.IsDeleted);
        if (item == null)
        {
            throw new UserFriendlyException($"成品备货申请{Number}明细行{itemId}不存在!");
        }

        item.Modify(spuCode, spuDescription, minSph, maxSph, minCyl, maxCyl, month1Qty, month2Qty, month3Qty, month4Qty, month5Qty, month6Qty, price);
        UpdateTotalQty();
    }

    /// <summary>
    /// 删除明细行(逻辑删除)
    /// </summary>
    /// <param name="itemId">明细行Id</param>
    public void DeleteItem(long itemId)
    {
        EndProductRequisitionItem? item = _endProductRequisitionItems.FirstOrDefault(x => x.Id == itemId && !x.IsDeleted);
        if (item == null)
        {
            return;
        }

        item.Delete();
        UpdateTotalQty();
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

        UpdateTotalQty();
    }

    /// <summary>
    /// 提交
    /// </summary>
    public void Commit()
    {
        EnsurePending();
        Status = nameof(EndProductRequisitionStatusEnum.PendingApproval);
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
    /// 汇总数量
    /// </summary>
    private void UpdateTotalQty()
    {
        TotalQty = _endProductRequisitionItems.Where(x => !x.IsDeleted).Sum(x => x.TotalQty);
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
