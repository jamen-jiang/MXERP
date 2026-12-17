namespace MXERP.Application.Summarys
{
    public class NotificationEventSummary
    {
        /// <summary>
        /// 通知事件
        /// </summary>
        public NotificationEvent NotificationEvent { get; set; } = default!;
        /// <summary>
        /// 部门列表
        /// </summary>
        public IEnumerable<Department> Departments { get; set; } = [];
    }
}