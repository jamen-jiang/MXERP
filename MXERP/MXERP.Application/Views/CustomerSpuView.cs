namespace MXERP.Application.Views
{
    public class CustomerSpuView
    {
        public CustomerSpu CustomerSpu { get; set; } = default!;
        public SalesSpu SalesSpu { get; set; } = default!;
        public Company Company { get; set; } = default!;
        public Brand Brand { get; set; } = default!;
        public IEnumerable<long>? AttachmentIds { get; set; }
    }
}