using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace AungTaKhonPOSAPI.Models
{
    public class PurchaseDetail : BaseModel
    {
        public Guid PurchaseId { get; set; }
        public Guid ProductId { get; set; }
        public double Quantity { get; set; }
        public decimal CostPerUnit { get; set; }
        public Purchase Purchase {get; set;}
    }
}