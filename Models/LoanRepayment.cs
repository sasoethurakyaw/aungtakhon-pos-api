using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace AungTaKhonPOSAPI.Models
{
    public class LoanRepayment : BaseModel
    {
        public Guid LoanId { get; set; }
        public Guid? LoanItemId { get; set; }
        public Guid? RolloverLoanId { get; set; }
        public Guid? ShiftId {get; set;}
        public SettlementMode SettlementMode { get; set; } = SettlementMode.LumpSum;
        public decimal TotalPaidAmount { get; set; }
        public decimal InterestPortion { get; set; }  // အတိုးထဲကနှုတ်ငွေ
        public decimal PrincipalPortion { get; set; } // အရင်းထဲကနှုတ်ငွေ
        public DateTime PaidDate { get; set; } = DateTime.UtcNow;
        public Loan Loan {get; set;}
        public LoanItem? LoanItem { get; set; }
        public Loan? RolloverLoan { get; set; }
        public Shift? Shift {get; set; }
    }

    public enum SettlementMode
    {
        LumpSum,
        ItemBased
    }
}