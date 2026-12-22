namespace MXERP.Application.Summarys
{
    public class EndProductCodeConfigSummary
    {
        /// <summary>
        /// 成品代码配置
        /// </summary>
        public EndProductCodeConfig EndProductCodeConfig { get; set; } = default!;

        /// <summary>
        /// 产品(左连接, 可能为空)
        /// </summary>
        public Spu Spu { get; set; } = default!;
    }
}
