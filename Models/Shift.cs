using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using moov_api.Controllers;

namespace AungTaKhonPOSAPI.Models
{
    public class Shift : BaseModel
    {
        public Guid ShopId { get; set; }
        public Guid UserId { get; set; }
        public DateTime OpeningTime {get; set;}
        public DateTime? ClosingTime {get; set;}
        public string OpeningBalance {get; set;}
        public string? ExpectedClosingBalance {get; set;}
        public string? ClosingTimeBalance {get; set;}
        public string? BalanceDifference {get; set;}
        public string? ClosingNote {get; set;}
        public Status Status {get; set;}

        public Shop Shop {get; set;}
        public ICollection<Expense>? Expenses {get; set;}
        public ICollection<LoanRepayment>? LoanRepayments {get; set; }
        public ICollection<Purchase>? Purchases {get; set; }
        public ICollection<Sale>? Sales {get; set;}
        public ICollection<Transaction>? Transactions {get; set; }
    }
    public enum Status
    {
        Open,
        Close
    }
}