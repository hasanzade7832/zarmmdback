using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace DM.Models
{
    public class Transaction : BaseDM
    {
        [ForeignKey("SellOrderID")]
        public Guid? SellOrderID { get; set; }
        public  virtual Order? SellOrder { get; set; }
        
        [ForeignKey("BuyOrderID")]
        public Guid? BuyOrderID { get; set; }
        public  virtual Order? BuyOrder { get; set; }

        public required double Price { get; set; }

        public required double Volume { get; set; }

        public required double Value { get; set; }

        public double? TotalCommission { get; set; }
    }
}