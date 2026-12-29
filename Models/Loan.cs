using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace AungTaKhonPOSAPI.Models
{
    public class Loan : BaseModel
    {
        public Guid CustomerId { get; set; }
        public Guid? SaleId { get; set; }
        public Guid? ParentLoanId { get; set; }
        public Guid? RolloverGroupId { get; set; }
        public decimal PrincipalAmount { get; set; } // အရင်း
        public decimal InterestRate { get; set; }    // အတိုးနှုန်း %
        public decimal CurrentBalance { get; set; }  // အရင်း + အတိုး လက်ကျန်
        public decimal CarriedOverInterest { get; set; }
        public DateTime StartDate { get; set; } = DateTime.UtcNow;
        public LoanStatus Status { get; set; } = LoanStatus.Active; // "Active", "Settled", "RolledOver"
        public Customer Customer {get; set;}
        public Sale? Sale { get; set; }
        public Loan? ParentLoan { get; set; }
        public ICollection<LoanItem> LoanItems { get; set; }
        public ICollection<LoanRepayment> LoanRepayments { get; set; }
        public ICollection<InterestAccrual> InterestAccruals {get; set;}
    }
    public enum LoanStatus
    {
        Active,
        Settled,
        RolledOver
    }
}
