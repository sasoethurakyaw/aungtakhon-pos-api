using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace AungTaKhonPOSAPI.Models
{
    public class Sale : BaseModel
    {
        public Guid? CustomerId { get; set; }
        public Guid? ShiftId {get; set;}
        public DateTime SaleDate { get; set; } = DateTime.UtcNow;
        public decimal TotalAmount { get; set; } // Bill စုစုပေါင်း
        public decimal Discount { get; set; }
        public decimal FinalAmount { get; set; } // Discount နှုတ်ပြီးတန်ဖိုး
        public decimal PaidAmount { get; set; }  // တကယ်ပေးသွားတဲ့ငွေ
        public PaymentStatus PaymentStatus { get; set; }
        public PaymentMethod PaymentMethod {get; set;}
        public Customer? Customer {get; set;}
        public Shift? Shift {get; set;}
        public ICollection<SaleDetail> SaleDetails { get; set; }
    }
    public enum PaymentStatus
    {
        Paid,
        Partial,
        Credit
    }
    public enum PaymentMethod
    {
        Cash,
        Kpay,
        WavePay,
        Cashless
    }
}