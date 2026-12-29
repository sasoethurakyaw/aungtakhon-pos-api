using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace AungTaKhonPOSAPI.Models
{
    public class Category : BaseModel
    {
        public string Name { get; set; } = default;
        public string? Description { get; set; }
        public ICollection<Product> Products {get; set;}
    }
}