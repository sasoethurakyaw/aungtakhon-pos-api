using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace AungTaKhonPOSAPI.Models
{
    public class Inventory : BaseModel
    {
        public Guid ProductId { get; set; }
        public double Quantity { get; set; }
        public DateTime LastUpdated { get; set; } = DateTime.UtcNow;
        public Product Product {get; set;}
    }
}