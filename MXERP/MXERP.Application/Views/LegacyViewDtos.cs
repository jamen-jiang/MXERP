namespace MXERP.Application.Views;

/// <summary>
/// 旧项目批量订单项镜种范围的视图占位类型。
/// </summary>
public class BulkOrderItemRange
{
    public long Id { get; set; }
    public long? BulkOrderItemId { get; set; }
    public long SalesSpuId { get; set; }
    public long SalesSkuId { get; set; }
    public double Qty { get; set; }
    public double DeductQty { get; set; }
    public double CustomizedQty { get; set; }
    public double LeaveStockQty { get; set; }
    public IDictionary<string, object?>? SpecAttributes { get; set; }
    public IDictionary<string, object?>? OtherAttributes { get; set; }
}

/// <summary>
/// 旧项目错误事件视图的占位类型。
/// </summary>
public class ErrorEvent
{
    public ICollection<ErrorEvent_Department> ErrorEvent_Departments { get; set; } = new List<ErrorEvent_Department>();
    public string Type { get; set; } = string.Empty;
    public string? To { get; set; }
    public string? Cc { get; set; }
    public string Subject { get; set; } = string.Empty;
    public string Template { get; set; } = string.Empty;
    public string? Remark { get; set; }
}

/// <summary>
/// 旧项目通知事件视图的占位类型。
/// </summary>
public class NotificationEvent
{
    public ICollection<NotificationEvent_Department> NotificationEvent_Departments { get; set; } = new List<NotificationEvent_Department>();
    public string OrderType { get; set; } = string.Empty;
    public string OrderStatus { get; set; } = string.Empty;
    public string Subject { get; set; } = string.Empty;
    public string? Template { get; set; }
    public string? Remark { get; set; }
}
/// <summary>
/// 旧项目错误事件部门关联的占位类型。
/// </summary>
public class ErrorEvent_Department
{
    public long DepartmentId { get; set; }
    public bool IsDeleted { get; set; }
}

/// <summary>
/// 旧项目通知事件部门关联的占位类型。
/// </summary>
public class NotificationEvent_Department
{
    public long DepartmentId { get; set; }
    public bool IsDeleted { get; set; }
}
