using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace AungTaKhonPOSAPI.Models
{
    public class InterestAccrual : BaseModel
    {
        public Guid LoanId { get; set; }
        public decimal AccruedAmount { get; set; }   // တိုးလာသောအတိုး
        public DateTime AccruedDate { get; set; } = DateTime.UtcNow;
        public Loan Loan {get; set;}
    }
}