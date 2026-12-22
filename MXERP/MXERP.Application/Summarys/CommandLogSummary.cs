namespace MXERP.Application.Summarys
{
    public class CommandLogSummary
    {
        /// <summary>
        /// 命令日志
        /// </summary>
        public CommandLog CommandLog { get; set; } = default!;

        /// <summary>
        /// 操作日志
        /// </summary>
        public OperationLog OperationLog { get; set; } = default!;
    }
}
