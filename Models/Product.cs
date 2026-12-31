using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace AungTaKhonPOSAPI.Models
{
    public class Product : BaseModel
    {
        public string Name { get; set; } = default;
        public Guid CategoryId {get; set;}
        public Guid BrandId {get; set;}
        public string? BarCode {get; set;}
        public string? Image {get; set; }
        public UnitName UnitName {get; set;} = UnitName.ဖာ;
        public int? LowStockLevel {get; set;}

        //pricing
        public decimal WeightedAverageCost {get; set;}
        public decimal BasePrice {get; set;}
        public decimal WholeSalePrice {get; set;}
        public int? WholeSalePriceApplyQuantity {get; set;}
        public decimal? DiscountPrice {get; set;}
        public bool IsDiscount = false;

        //Service Fields
        public bool? IsService {get; set;}
        public ServiceType? ServiceType {get; set;}
        public ServiceFlow? ServiceFlow {get; set;}
        public decimal? ServiceFee {get; set;}
        public ServiceFeeMethod? ServiceFeeMethod {get; set;}
        public decimal? ServiceFeeAppliedOnAmount {get; set;}

        //Cashless Asset
        public bool? IsCashlessAsset {get; set;}
        public Guid? LinkedProductId {get; set;}
        public string? CashlessAssetPostfixName {get; set;}
        
        public Category Category {get; set;}
        public Brand Brand {get; set;}
        public ICollection<StockMovement>? StockMovements {get; set;}
        public Inventory Inventory {get; set;}
        public ICollection<SaleDetail> SaleDetail {get; set;}

    }
    public enum UnitName
    {
        ဖာ,
        ထုပ်,
        ကဒ်,
        ခု,
        တွဲ
    }
    public enum ServiceType
    {
        KPay,
        WavePay,
        AYAPay,
        WaveMoney,
        MPitesan,
        TrustyPay
    }
    public enum ServiceFlow
    {
        ငွေသွင်း,
        ငွေထုတ်,

    }
    public enum ServiceFeeMethod
    {
        Fixed,
        Percentage
    }
}