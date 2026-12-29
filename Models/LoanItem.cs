namespace AungTaKhonPOSAPI.Models
{
    public class LoanItem : BaseModel
    {
        public Guid LoanId { get; set; }
        public Guid SaleDetailId { get; set; }
        public Guid ProductId { get; set; }
        public double OriginalQuantity { get; set; }
        public double RemainingQuantity { get; set; }
        public decimal UnitPrice { get; set; }
        public decimal OriginalPrincipal { get; set; }
        public decimal RemainingPrincipal { get; set; }
        public DateTime StartDate { get; set; } = DateTime.UtcNow;
        public LoanItemStatus Status { get; set; } = LoanItemStatus.Active;

        public Loan Loan { get; set; }
        public SaleDetail SaleDetail { get; set; }
        public Product Product { get; set; }
        public ICollection<LoanRepayment> LoanRepayments { get; set; }
    }

    public enum LoanItemStatus
    {
        Active,
        Settled,
        RolledOver
    }
}
