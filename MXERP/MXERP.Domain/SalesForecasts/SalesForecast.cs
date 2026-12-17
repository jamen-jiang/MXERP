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
    /// 客户Id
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
    }

    /// <summary>
    /// 提交
    /// </summary>
    public void Commit()
    {
        EnsurePending();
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

    /// <inheritdoc />
    public override string GetSerialNumberType()
    {
        return nameof(SerialNumberTypeEnum.SalesForecast);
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
