using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace AungTaKhonPOSAPI.Models
{
    public class Supplier : BaseModel
    {
        public string Name { get; set; } = default!;
        public string? ContactPerson { get; set; }
        public string? Phone { get; set; }
        public decimal? TotalOwedBalance {get; set; }
        public ICollection<Purchase> Purchases {get; set; }
    }
}