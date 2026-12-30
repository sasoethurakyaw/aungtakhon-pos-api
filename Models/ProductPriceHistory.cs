namespace AungTaKhonPOSAPI.Models
{
    public class ProductPriceHistory : BaseModel
    {
        public Guid ProductId { get; set; }
        public decimal OldBasePrice { get; set; }
        public decimal NewBasePrice { get; set; }
        public decimal? OldDiscountPrice { get; set; }
        public decimal? NewDiscountPrice { get; set; }
        public decimal OldWholeSalePrice { get; set; }
        public decimal NewWholeSalePrice { get; set; }
        public decimal OldCost { get; set; }
        public decimal NewCost { get; set; }
        public string? ChangedBy { get; set; }
        public string? ChangeReason { get; set; }
        public DateTime ChangedAt { get; set; } = DateTime.UtcNow;

        public Product Product { get; set; }
    }
}
