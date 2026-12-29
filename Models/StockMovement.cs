using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace AungTaKhonPOSAPI.Models
{
    public class StockMovement : BaseModel
    {
        public Guid ProductId { get; set; }
        public double Quantity { get; set; } // + for In, - for Out
        public string MovementType { get; set; } = default!; // "Sale", "Purchase", "Damage", "Return"
        public Guid? ReferenceId { get; set; } // SaleId or PurchaseId
        public string? Note { get; set; }
        public DateTime StockMovementDate = DateTime.UtcNow;
        public Product Product {get; set;}
    }
}