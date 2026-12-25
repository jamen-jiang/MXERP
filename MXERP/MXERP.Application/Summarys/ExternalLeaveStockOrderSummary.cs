namespace MXERP.Application.Summarys
{
    /// <summary>
    /// 外部出库单视图(扁平只读模型): 主表字段全部摊平, 关联门店/公司/销售产品/产品/供应商只用标量列
    /// </summary>
    public class ExternalLeaveStockOrderSummary
    {
        public ExternalLeaveStockOrder ExternalLeaveStockOrder { get; set; } = default!;
        public Store Store { get; set; } = default!;
        public CustomerGroup CustomerGroup { get; set; } = default!;
        public SalesSpu SalesSpu { get; set; } = default!;
        public SpuSummary SpuSummary { get; set; } = default!;
        public IEnumerable<ExternalLeaveStockOrderTrackingSummary> ExternalLeaveStockOrderTrackingSummarys { get; set; } =
        [];
        public IEnumerable<AuditLog> AuditLogs { get; set; } = [];
    }
}
