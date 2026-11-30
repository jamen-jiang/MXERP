using MXERP.Domain.Companies;
using MXERP.Domain.Departments;
using MXERP.Domain.LeaveStockPlans;
using MXERP.Domain.Stores;

namespace MXERP.Application.LeaveStockPlans.Queries;

/// <summary>
/// 出库计划查询的中间形状: 计划左连接部门/门店/公司
/// <para>对应 Java 侧 LeaveStockPlanQueryMapper.xml 的 From 片段(三个 LEFT JOIN)。</para>
/// </summary>
public sealed class LeaveStockPlanJoinShape
{
    /// <summary>
    /// 出库计划
    /// </summary>
    public LeaveStockPlan Plan { get; set; } = null!;

    /// <summary>
    /// 部门(可空)
    /// </summary>
    public Department? Department { get; set; }

    /// <summary>
    /// 门店(可空)
    /// </summary>
    public Store? Store { get; set; }

    /// <summary>
    /// 公司(可空)
    /// </summary>
    public Company? Company { get; set; }
}
