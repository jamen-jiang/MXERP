namespace MXERP.Application.Summarys;

/// <summary>
/// 旧项目错误事件视图的占位类型。
/// </summary>
public class ErrorEvent
{
    /// <summary>
    /// 错误事件部门关联列表
    /// </summary>
    public ICollection<ErrorEvent_Department> ErrorEvent_Departments { get; set; } = new List<ErrorEvent_Department>();
    /// <summary>
    /// 类型
    /// </summary>
    public string Type { get; set; } = string.Empty;
    /// <summary>
    /// 收件人
    /// </summary>
    public string? To { get; set; }
    /// <summary>
    /// 抄送
    /// </summary>
    public string? Cc { get; set; }
    /// <summary>
    /// 主题
    /// </summary>
    public string Subject { get; set; } = string.Empty;
    /// <summary>
    /// 模板
    /// </summary>
    public string Template { get; set; } = string.Empty;
    /// <summary>
    /// 备注
    /// </summary>
    public string? Remark { get; set; }
}

/// <summary>
/// 旧项目通知事件视图的占位类型。
/// </summary>
public class NotificationEvent
{
    /// <summary>
    /// 通知事件部门关联列表
    /// </summary>
    public ICollection<NotificationEvent_Department> NotificationEvent_Departments { get; set; } = new List<NotificationEvent_Department>();
    /// <summary>
    /// 订单类型
    /// </summary>
    public string OrderType { get; set; } = string.Empty;
    /// <summary>
    /// 订单状态
    /// </summary>
    public string OrderStatus { get; set; } = string.Empty;
    /// <summary>
    /// 主题
    /// </summary>
    public string Subject { get; set; } = string.Empty;
    /// <summary>
    /// 模板
    /// </summary>
    public string? Template { get; set; }
    /// <summary>
    /// 备注
    /// </summary>
    public string? Remark { get; set; }
}
/// <summary>
/// 旧项目错误事件部门关联的占位类型。
/// </summary>
public class ErrorEvent_Department
{
    /// <summary>
    /// 部门Id
    /// </summary>
    public long DepartmentId { get; set; }
    /// <summary>
    /// 是否删除
    /// </summary>
    public bool IsDeleted { get; set; }
}

/// <summary>
/// 旧项目通知事件部门关联的占位类型。
/// </summary>
public class NotificationEvent_Department
{
    /// <summary>
    /// 部门Id
    /// </summary>
    public long DepartmentId { get; set; }
    /// <summary>
    /// 是否删除
    /// </summary>
    public bool IsDeleted { get; set; }
}
