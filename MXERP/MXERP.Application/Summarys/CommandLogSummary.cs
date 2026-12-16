namespace MXERP.Application.Views
{
    public class CommandLogSummary
    {
        public CommandLog CommandLog { get; set; } = default!;
        public OperationLog? OperationLog { get; set; }
    }
}