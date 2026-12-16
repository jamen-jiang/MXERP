namespace MXERP.Application.Summarys
{
    public class ErrorEventSummary
    {
        public ErrorEvent ErrorEvent { get; set; } = default!;
        public IEnumerable<Department> Departments { get; set; } = [];
    }
}