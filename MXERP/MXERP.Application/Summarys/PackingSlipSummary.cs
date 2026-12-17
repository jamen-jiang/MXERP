namespace MXERP.Application.Summarys
{
    public class PackingSlipSummary
    {
        /// <summary>
        /// 装箱单
        /// </summary>
        public PackingSlip PackingSlip { get; set; } = default!;
        /// <summary>
        /// 门店
        /// </summary>
        public Store Store { get; set; } = default!;
    }
}
