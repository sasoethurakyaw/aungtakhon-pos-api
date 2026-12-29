using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Security.Principal;
using Microsoft.EntityFrameworkCore.Infrastructure.Internal;

namespace AungTaKhonPOSAPI.Models
{
    public class Account : BaseModel
    {
        public Guid ShopId {get; set;}
        public string AccountName {get; set;}
        public AccountType AccountType {get; set;}
        public decimal CurrentBalance {get; set;}
        public Shop Shop {get; set;}
        public ICollection<Transaction>? Transactions {get; set;}
    }
    public enum AccountType
    {
        Cash,
        KPay,
        WavePay,
        AYAPay,
    }
}