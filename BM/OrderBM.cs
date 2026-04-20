using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static Variables.Enums;

namespace BM
{
    public class GetOrderInfoRequest
    {
        public Guid OrderID { get; set; }
    }

    public class AddOrder
    {
        public OrderSide OrderSide { get; set; }

        public required Guid StockID { get; set; }

        public required double Volume { get; set; }

        public required double Price { get; set; }
    }

    public class EditOrder
    {
        public Guid OrderID { get; set; }

        public Guid StockID { get; set; }

        public double? Volume { get; set; }

        public double? Price { get; set; }

        public bool IsEasyTrade { get; set; }
    }

    public class OrderInfo
    {
        public Guid ID { get; set; }

        public OrderSide OrderSide { get; set; }

        public OrderStatus OrderStatus { get; set; }

        public required Guid StockID { get; set; }

        public required double Volume { get; set; }

        public required double NotExecutedVolume { get; set; }

        public required double Price { get; set; }

        public required double Value { get; set; }

        public bool IsActive { get; set; }

        public DateTime? ExecutedDate { get; set; }
        public DateTime DateCreate { get; set; }

        public double? CommissionToman { get; set; }
        public Guid? UserID { get; set; }
        public bool IsEasyTrade { get; set; }

    }

    public class StoreOrderRequest
    {
        public Guid OrderID { get; set; }
    }

    public class RejectOrder
    {
        public Guid OrderID { get; set; }
        public Guid? UserID { get; set; }
        public OrderSide OrderSide { get; set; }

        public required Guid StockID { get; set; }

        public required double Volume { get; set; }

        public required double Price { get; set; }
    }



}
