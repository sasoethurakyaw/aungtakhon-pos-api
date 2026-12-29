using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace AungTaKhonPOSAPI.Models
{
    public class Expense : BaseModel
    {
        public string Category { get; set; } = default!; // "Rent", "Electricity", "Salary"
        public Guid? ShiftId {get; set;}
        public decimal Amount { get; set; }
        public string? Description { get; set; }
        public DateTime ExpenseDate { get; set; } = DateTime.UtcNow;
        public Shift? Shift {get; set;}
    }
}