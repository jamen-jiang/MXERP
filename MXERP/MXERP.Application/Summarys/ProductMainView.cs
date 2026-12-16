namespace MXERP.Application.Summarys
{
    public class ProductMainView
    {
        /// <summary>
        /// 产品类型
        /// </summary>
        public string Type { get; set; } = string.Empty;

        /// <summary>
        /// 产品代码
        /// </summary>
        public string Code { get; set; } = string.Empty;

        /// <summary>
        /// 同款产品代码
        /// </summary>
        public string? SameProductCode { get; set; }

        /// <summary>
        /// 供应商产品代码
        /// </summary>
        public string? SupplierProductCode { get; set; }

        /// <summary>
        /// 产品名称
        /// </summary>
        public string Name { get; set; } = string.Empty;

        /// <summary>
        /// 产品描述
        /// </summary>
        public string? Description { get; set; }

        /// <summary>
        /// 供应商代码
        /// </summary>
        public string SupplierCode { get; set; } = string.Empty;

        /// <summary>
        /// 供应商名称
        /// </summary>
        public string SupplierName { get; set; } = string.Empty;

        /// <summary>
        /// 供应商数字代码
        /// </summary>
        public string? SupplierNumber { get; set; }

        /// <summary>
        /// 单位
        /// </summary>
        public string Unit { get; set; } = string.Empty;

        /// <summary>
        /// 规格型号
        /// </summary>
        public string? Specification { get; set; }

        /// <summary>
        /// 采购价格
        /// </summary>
        public decimal? PurchasePrice { get; set; }

        /// <summary>
        /// 币种
        /// </summary>
        public string? CurrencyCode { get; set; }
    }
}