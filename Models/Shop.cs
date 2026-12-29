using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace AungTaKhonPOSAPI.Models
{
    public class Shop : BaseModel
    {
        public string Name { get; set; }
        public string? Location { get; set; }
        public ICollection<Account>? Accounts {get; set;}
        public ICollection<Shift>? Shifts {get; set;}
    }
}