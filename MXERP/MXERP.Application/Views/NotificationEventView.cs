namespace MXERP.Application.Views
{
    public class NotificationEventView
    {
        public NotificationEvent NotificationEvent { get; set; } = default!;
        public IEnumerable<Department> Departments { get; set; } = [];
    }
}