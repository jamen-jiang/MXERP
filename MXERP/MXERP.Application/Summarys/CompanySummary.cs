namespace MXERP.Application.Summarys
{
    public class CompanySummary
    {
        /// <summary>
        /// 公司
        /// </summary>
        public Company Company { get; set; } = default!;
        /// <summary>
        /// 币种
        /// </summary>
        public Currency Currency { get; set; } = default!;
    }
}