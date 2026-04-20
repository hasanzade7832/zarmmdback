using DM;
using DM.Models;
using System.ComponentModel.DataAnnotations.Schema;
using static Variables.Enums;


namespace DM.Models
{
    public class StockPriceSource : BaseDM
    {
        public required string SourceUrl { get; set; }
        public required string Name { get; set; }
        public required string Code { get; set; }
        public required double Price { get; set; }
    }
}