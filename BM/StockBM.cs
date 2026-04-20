using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static Variables.Enums;

namespace BM
{

    public class StockRequest
    {
        public Guid? ID { get; set; }
        public required string Name { get; set; }
        public string? Description { get; set; }
        public required double Price { get; set; }
        public required long PriceStep { get; set; }
        public required long DiffPriceStep { get; set; }
        public required double MinPrice { get; set; }
        public required double MaxPrice { get; set; }
        public required long DiffBuyPrice { get; set; }
        public required long DiffSellPrice { get; set; }
        public required double MinVoume { get; set; }
        public required double MaxVoume { get; set; }
        public required AutoMode Mode { get; set; } = AutoMode.Normal;
        public required StockStatus Status { get; set; } = StockStatus.BuyAndSell;
        public required StockTradingMode TradingMode { get; set; } = StockTradingMode.Weight;
        public required double UnitPriceRatio { get; set; }
        public required int DecimalNumber { get; set; }
        public required double MaxAutoMin { get; set; }
        public required double Balance { get; set; }
        public double CommissionTomanBase { get; set; }
        public double CommissionGoldBase { get; set; }
        public double CommissionTradeBase { get; set; }
        public Guid? PriceSourceID { get; set; }
    }

    public class StoreHubAddStock
    {
        public Guid? ID { get; set; }
        public string? Name { get; set; }
        public string? Description { get; set; }
        public double? Price { get; set; }
        public long? PriceStep { get; set; }
        public long? DiffPriceStep { get; set; }
        public double? MinPrice { get; set; }
        public double? MaxPrice { get; set; }
        public long? DiffBuyPrice { get; set; }
        public long? DiffSellPrice { get; set; }
        public double? MinVoume { get; set; }
        public double? MaxVoume { get; set; }
        public AutoMode? Mode { get; set; } = AutoMode.Normal;
        public StockStatus? Status { get; set; } = StockStatus.BuyAndSell;
        public StockTradingMode? TradingMode { get; set; } = StockTradingMode.Weight;
        public double? UnitPriceRatio { get; set; }
        public int? DecimalNumber { get; set; }
        public double? MaxAutoMin { get; set; }
        public double? Balance { get; set; }
        public double? CommissionTomanBase { get; set; }
        public double? CommissionGoldBase { get; set; }
        public double? CommissionTradeBase { get; set; }
        public Guid? PriceSourceID { get; set; }
    }

    public class EditStockRequest
    {
        public Guid ID { get; set; }
        public string? Name { get; set; }
        public string? Description { get; set; }
        public double? Price { get; set; }
        public long? PriceStep { get; set; }
        public long? DiffPriceStep { get; set; }
        public double? MinPrice { get; set; }
        public double? MaxPrice { get; set; }
        public long? DiffBuyPrice { get; set; }
        public long? DiffSellPrice { get; set; }
        public double? MinVoume { get; set; }
        public double? MaxVoume { get; set; }
        public AutoMode? Mode { get; set; }
        public StockStatus? Status { get; set; }
        public StockTradingMode? TradingMode { get; set; }
        public double? UnitPriceRatio { get; set; }
        public int? DecimalNumber { get; set; }
        public double? MaxAutoMin { get; set; }
        public double? Balance { get; set; }
        public double? CommissionTomanBase { get; set; }
        public double? CommissionGoldBase { get; set; }
        public double? CommissionTradeBase { get; set; }
        public Guid? PriceSourceID { get; set; }
    }

    public class StockResponse
    {
        public Guid ID { get; set; }

        public required string Name { get; set; }
        public string? Description { get; set; }

        public double Balance { get; set; }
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

        public StockStatus Status { get; set; }

        public StockTradingMode TradingMode { get; set; }

        public AutoMode Mode { get; set; }
        public double? MaxAutoMin { get; set; }

        public double? UnitPriceRatio { get; set; }
        public int? DecimalNumber { get; set; }

        public double? CommissionTomanBase { get; set; }

        public double? CommissionGoldBase { get; set; }

        public double? CommissionTradeBase { get; set; }
        public Guid? PriceSourceID { get; set; }
    }

    //easy trade
    public class StockResponseAdmin
    {
        public Guid ID { get; set; }

        public required string Name { get; set; }
        public string? Description { get; set; }

        public double Balance { get; set; }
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

        public StockStatus Status { get; set; }

        public StockTradingMode TradingMode { get; set; }

        public AutoMode Mode { get; set; }
        public double? MaxAutoMin { get; set; }

        public double? UnitPriceRatio { get; set; }
        public int? DecimalNumber { get; set; }

        public double? CommissionTomanBase { get; set; }

        public double? CommissionGoldBase { get; set; }

        public double? CommissionTradeBase { get; set; }

        public DateTime DateCreate { get; set; }
        public Guid? PriceSourceID { get; set; }
    }

    //easy trade
    public class StockResponseClient
    {
        public Guid ID { get; set; }

        public string Name { get; set; }

        public double BuyPrice { get; set; }
        public double SellPrice { get; set; }

        public StockStatus Status { get; set; }

        public StockTradingMode TradingMode { get; set; }


        public DateTime DateCreate { get; set; }
    }


    public class DeleteStockRequest
    {
        public required Guid StockID { get; set; }
    }
}


