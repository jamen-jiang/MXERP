namespace MXERP.Application.Summarys
{
    public class ErrorEventSummary
    {
        /// <summary>
        /// 错误事件
        /// </summary>
        public ErrorEvent ErrorEvent { get; set; } = default!;
        /// <summary>
        /// 部门列表
        /// </summary>
        public IEnumerable<Department> Departments { get; set; } = [];
    }
}