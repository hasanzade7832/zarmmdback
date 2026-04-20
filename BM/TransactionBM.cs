using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static Variables.Enums;

namespace BM
{
    public class TransactionInfo
    {
        public Guid ID { get; set; }

        public Guid? SellOrderID { get; set; }

        public Guid? BuyOrderID { get; set; }

        public required double Price { get; set; }

        public required double Volume { get; set; }

        public required double Value { get; set; }

        public double? TotalCommission { get; set; }

        public DateTime DateCreate { get; set; }
    }
}
