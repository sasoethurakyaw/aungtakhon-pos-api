using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace AungTaKhonPOSAPI.Models
{
    public class Transaction : BaseModel
    {
        public ReferenceType ReferenceType { get; set; } = default!; // "Sale", "Purchase", "Repayment", "Expense"
        public Guid? ShiftId {get; set;}
        public Guid? AccountId {get; set;}
        public Guid ReferenceId { get; set; }
        public decimal Amount { get; set; }
        public CashflowType Type { get; set; } = default!; // "Cash-In", "Cash-Out"
        public DateTime TransactionDate { get; set; } = DateTime.UtcNow;
        public Shift? Shift {get; set; }
        public Account? Account {get; set;}
    }
    public enum ReferenceType
    {
        Sale,
        Purchase,
        Repayment,
        Expense,
        SupplierRepayment
    }
    public enum CashflowType
    {
        CashIn,
        CashOut
    }
}