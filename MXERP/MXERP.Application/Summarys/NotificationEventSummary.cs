namespace MXERP.Application.Summarys
{
    public class NotificationEventSummary
    {
        public NotificationEvent NotificationEvent { get; set; } = default!;
        public IEnumerable<Department> Departments { get; set; } = [];
    }
}