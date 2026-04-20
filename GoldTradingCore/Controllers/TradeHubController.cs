using Microsoft.AspNetCore.Mvc;
using DM.Models;
using BM;
using Microsoft.AspNetCore.Authorization;
using Hubs;
using Microsoft.AspNetCore.SignalR;
using DataAccess;
using DM;


namespace StockApiGTC.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class TradeHubController : Controller
    {
        private readonly IRepository<User> _userRepository;
        private readonly HubsService<TradeHub> _tradeHubService;

        public TradeHubController(IRepository<User> userRepository, HubsService<TradeHub> tradeHubService)
        {
            _tradeHubService = tradeHubService;
            _userRepository = userRepository;
        }

        [Authorize]
        [HttpGet]
        [Route("info/[action]")]
        public ActionResult<Dictionary<string, string>> HubUrl()
        {
            try
            {
                return Ok(
                        new Dictionary<string, string>
                        {
                            {"WithOutSSL", "ws://<baseUrl>/TradeHub"},
                            {"WithSSL", "wss://<baseUrl>/TradeHub"},
                        }
                    );
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [Authorize]
        [HttpGet]
        [Route("info/[action]")]
        public ActionResult<Dictionary<string, string>> HubMessages()
        {
            return Ok(
                    new Dictionary<string, string>
                    {
                        {"Handshake", "{\"protocol\":\"json\",\"version\":1}\u001e"},
                        {"Invocation", "{\"arguments\":[\"Param1\",\"Param2\"],\"target\":\"SendMessage\",\"type\":1}\u001e"},
                        {"Example", "{\"target\":\"GetFirtPageData\",\"arguments\":[\"eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9.eyJuYW1laWQiOiIxNjZhYjU4ZC04NTIzLTQzNTctMjIwZi0wOGRjZjgwMDg3OTMiLCJ1bmlxdWVfbmFtZSI6IjA5MTAwNTU2MDkyIiwibmJmIjoxNzMwNjQ0NDYyLCJleHAiOjE3MzA2NTIyNjIsImlhdCI6MTczMDY0NDQ2MiwiaXNzIjoiWW91ckFQSSIsImF1ZCI6IllvdXJBUElVc2VycyJ9.tLHKniwqvfIa0f_V6rWG1lcWHkZk6J9d_5MV9zmYO5c\"],\"type\":1}\u001e"}
                    }
                );

        }

        [Authorize]
        [HttpPost]
        [Route("test/[action]")]
        public ActionResult<string> BroadcastMessage(TestBroadcast request)
        {
            var username = User?.Identity?.Name;
            var user = _userRepository.FirstOrDefault(u => u.MobileNumber == username && u.IsVisible == true);

            if (request.UserID == null)
            {
                _ = _tradeHubService.SendToAll(request.Target, request.Message);
            }
            else
            {
                _ = _tradeHubService.SendToUser(request.UserID ?? Guid.Empty, request.Target, request.Message);
            }

            return Ok("Message has been broadcasted");
        }

        [Authorize]
        [HttpPost]
        [Route("invoke/[action]")]
        public ActionResult<List<StockResponse>> InitializeConnection(string token)
        {
            return Ok(new List<StockResponse>());
        }

        [Authorize]
        [HttpPost]
        [Route("invoke/[action]")]
        public ActionResult<FirstOpen> GetFirtPageData(string token, Guid stockID)
        {
            return Ok(
                new FirstOpen
                {
                    UserFinancialInfo = new UserFinancialInfo(),
                    UserPortfolioInfo = new UserPortfolioInfo(),
                    HeaderInfo = new HeaderInfo(),
                    OpenBuyOrders = [],
                    OpenSellOrders = [],
                    RecentTransactions = [],
                    UserOpenOrders = [],
                    UserOrdersHistory = [],
                });
        }

        [Authorize]
        [HttpPut]
        [Route("update/[action]")]
        public ActionResult<UpdateBuySellLists> UpdateBuySellLists()
        {
            return Ok(
                new UpdateBuySellLists
                {
                    OpenBuyOrders = [],
                    OpenSellOrders = [],
                });
        }

        [Authorize]
        [HttpPut]
        [Route("update/[action]")]
        public ActionResult<UserFinancialInfo> UpdateUserFinancial()
        {
            return Ok(new UserFinancialInfo());
        }

        [Authorize]
        [HttpPut]
        [Route("update/[action]")]
        public ActionResult<UserPortfolioInfo> UpdateUserPortfolio()
        {
            return Ok(new UserPortfolioInfo());
        }

        [Authorize]
        [HttpPut]
        [Route("update/[action]")]
        public ActionResult<List<TransactionInfo>> UpdateRecentTransactionsList()
        {
            return Ok(new List<TransactionInfo>());
        }

        [Authorize]
        [HttpPut]
        [Route("update/[action]")]
        public ActionResult<HeaderInfo> UpdateHeaderInfo()
        {
            return Ok(new HeaderInfo());
        }

        [Authorize]
        [HttpPut]
        [Route("update/[action]")]
        public ActionResult<StockResponse> UpdateStock()
        {
            return Ok(new StockResponse { Name = "Stock Name", Price = 0 });
        }

        [Authorize]
        [HttpPut]
        [Route("update/[action]")]
        public ActionResult<List<OrderInfo>> UpdateUserOpenOrdersList()
        {
            return Ok(new List<OrderInfo>());
        }

        [Authorize]
        [HttpPut]
        [Route("update/[action]")]
        public ActionResult<List<OrderInfo>> UpdateUserOrdersHistoryList()
        {
            return Ok(new List<OrderInfo>());
        }

        [Authorize]
        [HttpPut]
        [Route("update/[action]")]
        public ActionResult<List<AppSetting>> UpdateMarketStatus()
        {
            return Ok(new List<AppSetting>());
        }


        [Authorize]
        [HttpPut]
        [Route("update/[action]")]
        public ActionResult<TicketMessageInfo> AddNewTicekt()
        {
            return Ok(new TicketMessageInfo());
        }

    }
}
