using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using static Variables.Enums;

namespace DM.Models
{
    public class Stock : BaseDM
    {
        public required string Name { get; set; }
        public string? Description { get; set; }

        public double Balance { get; set; } // RemainingBalance
        public double SoldOutBalance { get; set; }

        public double? MinVoume { get; set; }
        public double? MaxVoume { get; set; }

        public required double Price { get; set; }
        public double? MinPrice { get; set; }
        public double? MaxPrice { get; set; }

        public long? DiffBuyPrice { get; set; }
        public long? DiffSellPrice { get; set; }

        public long? PriceStep { get; set; }
        public long? DiffPriceStep { get; set; }

        public StockStatus Status { get; set; } = StockStatus.BuyAndSell;

        public StockTradingMode TradingMode { get; set; } = StockTradingMode.Weight;

        public AutoMode Mode { get; set; } = AutoMode.Normal;
        public double? MaxAutoMin { get; set; }

        public double? UnitPriceRatio { get; set; } // Gram per Mesghaal
        public int? DecimalNumber { get; set; } 

        public double? CommissionTomanBase { get; set; }

        public double? CommissionGoldBase { get; set; }

        public double? CommissionTradeBase { get; set; }

        [ForeignKey("PriceSourceID")]
        public Guid? PriceSourceID { get; set; }
        public virtual StockPriceSource? PriceSource { get; set; }
    }
}