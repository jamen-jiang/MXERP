using System.Collections.Generic;
using MXERP.Domain.AuditLogs;
using MXERP.Domain.Common.Aggregates;
using MXERP.Domain.SerialNumbers;
using Snow.Exceptions;

namespace MXERP.Domain.SalesForecasts;

/// <summary>
/// 销售预估(对应 Excel 销售预估表单的表头信息, 单号 = Application Number)。
/// <para>产品行(销售代码/品牌/类型/名称/6 个月数量)下移到 <see cref="SalesForecastItem"/>。</para>
/// </summary>
public class SalesForecast : OrderAggregateRoot
{
    /// <summary>
    /// 部门Id
    /// </summary>
    public long DepartmentId { get; private set; }

    /// <summary>
    /// 客户组Id
    /// </summary>
    public long CustomerId { get; private set; }

    /// <summary>
    /// 项目名称(可空)
    /// </summary>
    public string? ProjectName { get; private set; }

    /// <summary>
    /// 销售地区
    /// </summary>
    public string SalesRegion { get; private set; } = string.Empty;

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
    public string Status { get; private set; } = nameof(SalesForecastStatusEnum.Pending);

    /// <summary>
    /// 产品行明细列表
    /// </summary>
    private readonly List<SalesForecastItem> _salesForecastItems;

    /// <summary>
    /// 产品行明细
    /// </summary>
    public IReadOnlyCollection<SalesForecastItem> SalesForecastItems
    {
        get { return _salesForecastItems.AsReadOnly(); }
    }

    /// <summary>
    /// 构造器(供 EF 使用)
    /// </summary>
    protected SalesForecast()
    {
        _salesForecastItems = new List<SalesForecastItem>();
    }

    /// <summary>
    /// 业务创建入口(产品行与校验随后补)
    /// </summary>
    internal SalesForecast(
        long departmentId,
        long customerId,
        string? projectName,
        string salesRegion,
        DateTime launchTime
    )
    {
        _salesForecastItems = new List<SalesForecastItem>();
        DepartmentId = departmentId;
        CustomerId = customerId;
        ProjectName = projectName;
        SalesRegion = salesRegion;
        LaunchTime = launchTime;
    }

    /// <summary>
    /// 修改表头(仅待提交)
    /// </summary>
    public void Update(
        long departmentId,
        long customerId,
        string? projectName,
        string salesRegion,
        DateTime launchTime
    )
    {
        EnsurePending();
        DepartmentId = departmentId;
        CustomerId = customerId;
        ProjectName = projectName;
        SalesRegion = salesRegion;
        LaunchTime = launchTime;
    }

    /// <summary>
    /// 添加产品行
    /// </summary>
    public void AddItem(
        string salesCode,
        string salesName,
        string brandCode,
        string type,
        double month1Qty,
        double month2Qty,
        double month3Qty,
        double month4Qty,
        double month5Qty,
        double month6Qty
    )
    {
        _salesForecastItems.Add(
            new SalesForecastItem(
                Id,
                salesCode,
                salesName,
                brandCode,
                type,
                month1Qty,
                month2Qty,
                month3Qty,
                month4Qty,
                month5Qty,
                month6Qty
            )
        );

        UpdateTotalQty();
    }

    /// <summary>
    /// 修改产品行
    /// </summary>
    /// <param name="itemId">产品行Id</param>
    /// <param name="salesCode">销售代码</param>
    /// <param name="salesName">品种名称</param>
    /// <param name="brandCode">品牌</param>
    /// <param name="type">类型</param>
    /// <param name="month1Qty">第1个月数量</param>
    /// <param name="month2Qty">第2个月数量</param>
    /// <param name="month3Qty">第3个月数量</param>
    /// <param name="month4Qty">第4个月数量</param>
    /// <param name="month5Qty">第5个月数量</param>
    /// <param name="month6Qty">第6个月数量</param>
    public void ModifyItem(
        long itemId,
        string salesCode,
        string salesName,
        string brandCode,
        string type,
        double month1Qty,
        double month2Qty,
        double month3Qty,
        double month4Qty,
        double month5Qty,
        double month6Qty
    )
    {
        SalesForecastItem? item = _salesForecastItems.FirstOrDefault(x => x.Id == itemId && !x.IsDeleted);
        if (item == null)
        {
            throw new UserFriendlyException($"销售预估{Number}产品行{itemId}不存在!");
        }

        item.Modify(salesCode, salesName, brandCode, type, month1Qty, month2Qty, month3Qty, month4Qty, month5Qty, month6Qty);
        UpdateTotalQty();
    }

    /// <summary>
    /// 删除产品行(逻辑删除)
    /// </summary>
    /// <param name="itemId">产品行Id</param>
    public void DeleteItem(long itemId)
    {
        SalesForecastItem? item = _salesForecastItems.FirstOrDefault(x => x.Id == itemId && !x.IsDeleted);
        if (item == null)
        {
            return;
        }

        item.Delete();
        UpdateTotalQty();
    }

    /// <summary>
    /// 删除全部产品行(逻辑删除)
    /// </summary>
    public void RemoveAllItems()
    {
        foreach (SalesForecastItem item in _salesForecastItems.Where(x => !x.IsDeleted))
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
        if (TotalQty <= 0)
        {
            throw new UserFriendlyException("销售预估总数量必须大于0!");
        }

        Status = nameof(SalesForecastStatusEnum.Submitted);
        Audit(nameof(AuditActionEnum.Commit));
    }

    /// <summary>
    /// 取消
    /// </summary>
    public void Cancel()
    {
        EnsurePending();
        Status = nameof(SalesForecastStatusEnum.Canceled);
        Audit(nameof(AuditActionEnum.Cancel));
    }

    /// <summary>
    /// 完成
    /// </summary>
    public void Finish()
    {
        if (Status != nameof(SalesForecastStatusEnum.Submitted))
        {
            throw new UserFriendlyException("只有已提交的销售预估才能完成!");
        }

        Status = nameof(SalesForecastStatusEnum.Finished);
        Audit(nameof(AuditActionEnum.Finish));
    }

    /// <inheritdoc />
    public override string GetSerialNumberType()
    {
        return nameof(SerialNumberTypeEnum.SalesForecast);
    }

    /// <summary>
    /// 汇总数量
    /// </summary>
    private void UpdateTotalQty()
    {
        TotalQty = _salesForecastItems.Where(x => !x.IsDeleted).Sum(x => x.TotalQty);
    }

    /// <summary>
    /// 仅允许待提交状态修改
    /// </summary>
    private void EnsurePending()
    {
        if (Status != nameof(SalesForecastStatusEnum.Pending))
        {
            throw new UserFriendlyException("只有待提交的销售预估才能修改!");
        }
    }
}
