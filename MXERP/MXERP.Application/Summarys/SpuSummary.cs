namespace MXERP.Application.Summarys
{
    public class SpuSummary
    {
        public Spu Spu { get; set; } = default!;
        public Supplier Supplier { get; set; } = default!;
        public SpuBrand SpuBrand { get; set; } = default!;
        public Currency Currency { get; set; } = default!;
        public Unit Unit { get; set; } = default!;
        public TaxRate TaxRate { get; set; } = default!;
        public IEnumerable<long> AttachmentIds { get; set; } = [];
        public IEnumerable<CompanySummary> Companies { get; set; } = [];
    }
}
