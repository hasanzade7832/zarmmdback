using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static Variables.Enums;

namespace BM
{
    public class HeaderInfo
    {
        public Guid StockID { get; set; }
        public int LastPrice { get; set; }
        public int ChangingPercent24H { get; set; }
        public int LowestPrice24H { get; set; }
        public int HighestPrice24H { get; set; }
        public int TransactionsVolume24H { get; set; }
        public int AssociationPrice { get; set; }
    }
}
