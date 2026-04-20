using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static Variables.Enums;

namespace BM
{
    public class FirstOpen
    {
        public required UserFinancialInfo UserFinancialInfo { get; set; }
        public required UserPortfolioInfo? UserPortfolioInfo { get; set; }
        public required HeaderInfo HeaderInfo { get; set; }
        public required List<OrderInfo> OpenBuyOrders { get; set; } = [];
        public required List<OrderInfo> OpenSellOrders { get; set; } = [];
        public required List<TransactionInfo> RecentTransactions { get; set; } = [];
        public required List<OrderInfo>? UserOpenOrders { get; set; } = [];
        public required List<OrderInfo>? UserOrdersHistory { get; set; } = [];
    }

    public class UpdateBuySellLists
    {
        public required List<OrderInfo> OpenBuyOrders { get; set; } = [];
        public required List<OrderInfo> OpenSellOrders { get; set; } = [];
    }

    public class TestBroadcast
    {
        public Guid? UserID { get; set; }
        public required string Target { get; set; }
        public required object Message { get; set; }
    }
}
