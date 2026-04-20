using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static Variables.Enums;

namespace BM
{
    public class StockPriceSourceBaseBM
    {
        public required Guid ID { get; set; }
    }

    public class StockPriceSourceAddRequest
    {
        public required string SourceUrl { get; set; }
        public required string Name { get; set; }
        public required string Code { get; set; }
        public required double Price { get; set; }
    }

    public class StockPriceSourceResponse : StockPriceSourceBaseBM
    {
        public required string SourceUrl { get; set; }
        public required string Name { get; set; }
        public required string Code { get; set; }
        public required double Price { get; set; }
    }

    public class StockPriceSourceEditRequest : StockPriceSourceBaseBM
    {
        public string? SourceUrl { get; set; }
        public string? Name { get; set; }
        public string? Code { get; set; }
        public double? Price { get; set; }
    }

    public class StockPriceSourceAddOrEditRequest
    {
        public string? SourceUrl { get; set; }
        public string? Name { get; set; }
        public string? Code { get; set; }
        public double? Price { get; set; }
    }
}
