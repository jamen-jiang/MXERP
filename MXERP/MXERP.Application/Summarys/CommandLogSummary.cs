namespace MXERP.Application.Summarys
{
    public class CommandLogSummary
    {
        public CommandLog CommandLog { get; set; } = default!;
        public OperationLog? OperationLog { get; set; }
    }
}