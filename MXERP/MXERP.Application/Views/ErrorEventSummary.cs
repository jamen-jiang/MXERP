namespace MXERP.Application.Views
{
    public class ErrorEventSummary
    {
        public ErrorEvent ErrorEvent { get; set; } = default!;
        public IEnumerable<Department> Departments { get; set; } = [];
    }
}