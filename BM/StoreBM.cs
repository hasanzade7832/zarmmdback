using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using static Variables.Enums;

namespace BM
{
    public class StoreInfo
    {
        public required string Name { get; set; }
        public string? AboutUs { get; set; }
        public StoreStatus Status { get; set; }
    }

    public class SetStoreStatusRequest
    {
        public StoreStatus Status { get; set; }
    }

    public class StoreGetFirstPageDataClientResponse
    {
        public required List<StockResponseClient> Stocks { get; set; }
        public required StoreStatus StoreStatus { get; set; }
        public GroupInfo? GroupInfo { get; set; }
    }

    public class StoreGetFirstPageDataAdminResponse
    {
        public required List<StockResponseAdmin> Stocks { get; set; }
        public required StoreStatus StoreStatus { get; set; }
    }

    public class AddStoreRequest
    {
        public required string Name { get; set; }
        public string? AboutUs { get; set; }
    }

    public class AddStoreResponse
    {
        public required string Name { get; set; }
        public string? AboutUs { get; set; }
        public required StoreStatus Status { get; set;}
    }
}
