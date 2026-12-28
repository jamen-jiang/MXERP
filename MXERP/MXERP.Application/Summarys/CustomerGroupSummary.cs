namespace MXERP.Application.Summarys
{
    public class CustomerGroupSummary
    {
        /// <summary>
        /// 客户分组
        /// </summary>
        public CustomerGroup CustomerGroup { get; set; } = default!;
        /// <summary>
        /// 币种
        /// </summary>
        public Currency Currency { get; set; } = default!;
    }
}
