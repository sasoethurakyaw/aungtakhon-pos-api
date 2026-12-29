using System.Collections;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace AungTaKhonPOSAPI.Models
{
    public class Purchase : BaseModel
    {
        public Guid? SupplierId { get; set; }
        public Guid? ShiftId {get; set;}
        public DateTime PurchaseDate { get; set; } = DateTime.UtcNow;
        public decimal TotalCost { get; set; }
        public decimal? PaidAmount {get; set;}
        public PayablePaymentStatus? PaymentStatus { get; set; }
        public Supplier? Supplier {get; set;}
        public Shift? Shift {get; set;}
        public ICollection<PurchaseDetail> PurchaseDetails {get; set;}
    }
    public enum PayablePaymentStatus
    {
      Paid,
      Partial,
      Debt  
    }
}