namespace MXERP.Application.Views
{
    public class CustomerSpuView
    {
        public CustomerSpu CustomerSpu { get; set; } = default!;
        public SalesSpu? SalesSpu { get; set; }
        public Company? Company { get; set; }
        public Brand? Brand { get; set; }
        public IEnumerable<long>? AttachmentIds { get; set; }
    }
}
