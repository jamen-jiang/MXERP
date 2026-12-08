namespace MXERP.Application.Views
{
    public class ErrorEventView
    {
        public ErrorEvent ErrorEvent { get; set; } = default!;
        public IEnumerable<Department> Departments { get; set; } = [];
    }
}