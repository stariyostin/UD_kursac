namespace UD_kursac.DTO
{
    public class OfferCard
    {
        public int SupplierProductID { get; set; }
        public string ProductName { get; set; }
        public string SupplierName { get; set; }
        public decimal Price { get; set; }
        public decimal MinOrderQty { get; set; }
        public int LeadTimeDays { get; set; }
        public bool? IsAvailable { get; set; }
    }
}
