using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using static Variables.Enums;

namespace DM.Models
{
    public class Order : BaseDM
    {
        public OrderSide OrderSide { get; set; }

        public OrderStatus OrderStatus { get; set; }

        [ForeignKey("StockID")]
        public Guid? StockID { get; set; }
        public virtual Stock? Stock { get; set; }

        public required double Volume { get; set; }

        public required double NotExecutedVolume { get; set; }

        public required double Price { get; set; }

        public required double Value { get; set; }

        public bool IsActive { get; set; }

        public DateTime? ExecutedDate { get; set; }

        public double? CommissionToman { get; set; }

        [ForeignKey("UserID")]
        public Guid? UserID { get; set; }
        public virtual User? User { get; set; }

        public bool IsEasyTrade { get; set; } = false;
    }
}