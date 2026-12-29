using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace AungTaKhonPOSAPI.Models
{
    public class SaleDetail : BaseModel
    {
        public Guid SaleId { get; set; }
        public Guid ProductId { get; set; }
        public double Quantity { get; set; }
        public decimal OriginalPrice {get; set;}
        public decimal UnitPrice { get; set; } 
        public decimal SubTotal { get; set; }
        public Sale Sale {get; set;}
        public Product Product {get; set;}
    }
}