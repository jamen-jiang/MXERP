namespace MXERP.Application.Summarys
{
    public class CustomerSpuSummary
    {
        public CustomerSpu CustomerSpu { get; set; } = default!;
        public SalesSpu? SalesSpu { get; set; }
        public Company? Company { get; set; }
        public Brand? Brand { get; set; }
        public IEnumerable<long>? AttachmentIds { get; set; }
    }
}
