using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace AungTaKhonPOSAPI.Models
{
    public class Customer : BaseModel
    {
        public string Name { get; set; } = default!;
        public string Phone { get; set; } = default!;
        public string? Address { get; set; }
        public ICollection<Loan>? Loans {get; set;}
        public ICollection<Sale>? Sales {get; set; }
    }
}