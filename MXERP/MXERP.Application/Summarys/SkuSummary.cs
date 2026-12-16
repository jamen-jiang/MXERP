namespace MXERP.Application.Summarys
{
    public class SkuSummary
    {
        public Sku Sku { get; set; } = default!;
        public Spu Spu { get; set; } = default!;
        public Supplier Supplier { get; set; } = default!;
        public SpuBrand SpuBrand { get; set; } = default!;
        public Currency Currency { get; set; } = default!;
        public Unit Unit { get; set; } = default!;
        public TaxRate TaxRate { get; set; } = default!;
    }
}