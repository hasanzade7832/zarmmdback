using Microsoft.AspNetCore.Mvc;
using DM.Models;
using BM;
using Microsoft.AspNetCore.Authorization;
using Hubs;
using Microsoft.AspNetCore.SignalR;
using DataAccess;
using DM;
using Variables;


namespace StockApiGTC.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class StoreHubController : Controller
    {
        private readonly IRepository<User> _userRepository;
        private readonly HubsService<StoreHub> _storeHubService;

        public StoreHubController(IRepository<User> userRepository, HubsService<StoreHub> storeHubService)
        {
            _storeHubService = storeHubService;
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
                            {"WithOutSSL", "ws://<baseUrl>/StoreHub"},
                            {"WithSSL", "wss://<baseUrl>/StoreHub"},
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
                        {"Example", "{\"target\":\"GetFirstPageData\",\"arguments\":[\"eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9.eyJuYW1laWQiOiIxNjZhYjU4ZC04NTIzLTQzNTctMjIwZi0wOGRjZjgwMDg3OTMiLCJ1bmlxdWVfbmFtZSI6IjA5MTAwNTU2MDkyIiwibmJmIjoxNzMwNjQ0NDYyLCJleHAiOjE3MzA2NTIyNjIsImlhdCI6MTczMDY0NDQ2MiwiaXNzIjoiWW91ckFQSSIsImF1ZCI6IllvdXJBUElVc2VycyJ9.tLHKniwqvfIa0f_V6rWG1lcWHkZk6J9d_5MV9zmYO5c\"],\"type\":1}\u001e"}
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
                _ = _storeHubService.SendToAll(request.Target, request.Message);
            }
            else
            {
                _ = _storeHubService.SendToUser(request.UserID ?? Guid.Empty, request.Target, request.Message);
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
        public void GetFirstPageDataClient(string token) => Ok();

        [Authorize]
        [HttpPost]
        [Route("invoke/[action]")]
        public void GetFirstPageDataAdmin(string token) => Ok();

        [Authorize]
        [HttpPost]
        [Route("invoke/[action]")]
        public void AddStock(string token, StockRequest request) => Ok();

        [Authorize]
        [HttpPost]
        [Route("invoke/[action]")]
        public void EditStock(string token, StockRequest request) => Ok();

        [Authorize]
        [HttpPost]
        [Route("invoke/[action]")]
        public void SetStoreStatus(string token, SetStoreStatusRequest request) => Ok();

        [Authorize]
        [HttpPost]
        [Route("invoke/[action]")]
        public void GetStoreOrdersAdmin(string token) => Ok();

        [Authorize]
        [HttpPost]
        [Route("invoke/[action]")]
        public void GetStoreOrdersClient(string token) => Ok();

        [Authorize]
        [HttpPost]
        [Route("invoke/[action]")]
        public void AcceptStoreOrder(string token, StoreOrderRequest request) => Ok();

        [Authorize]
        [HttpPost]
        [Route("invoke/[action]")]
        public void RejectStoreOrder(string token, StoreOrderRequest request) => Ok();

        [Authorize]
        [HttpDelete]
        [Route("invoke/[action]")]
        public ActionResult<List<OrderInfo>> DeleteStock(string token, Guid ID) => Ok(new List<OrderInfo>());



        [Authorize]
        [HttpPut]
        [Route("update/[action]")]
        public ActionResult<String> ErrorOnStoreHub() => Ok("User ID Not Found");

        [Authorize]
        [HttpPut]
        [Route("update/[action]")]
        public ActionResult<StoreGetFirstPageDataAdminResponse> UpdateStocksListAdmin() => Ok(
            new StoreGetFirstPageDataAdminResponse { Stocks = [], StoreStatus = Enums.StoreStatus.Online });

        [Authorize]
        [HttpPut]
        [Route("update/[action]")]
        public ActionResult<StoreGetFirstPageDataClientResponse> UpdateStocksListClient() => Ok(
            new StoreGetFirstPageDataClientResponse { Stocks = [], StoreStatus = Enums.StoreStatus.Online });

        [Authorize]
        [HttpPut]
        [Route("update/[action]")]
        public ActionResult<Store> UpdateStoreStatus() => Ok(new Store { Name = "Store Name", Status = Enums.StoreStatus.Online });

        [Authorize]
        [HttpPut]
        [Route("update/[action]")]
        public ActionResult<List<OrderInfo>> UpdateStoreOrdersAdmin() => Ok(new List<OrderInfo>());

        [Authorize]
        [HttpPut]
        [Route("update/[action]")]
        public ActionResult<List<OrderInfo>> UpdateStoreOrdersClient() => Ok(new List<OrderInfo>());

        [Authorize]
        [HttpPut]
        [Route("update/[action]")]
        public ActionResult<StockResponseClient> UpdateStockAdmin() => Ok(new StockResponseClient());

        [Authorize]
        [HttpPut]
        [Route("update/[action]")]
        public ActionResult<StockResponseClient> UpdateStockClient() => Ok(new StockResponseClient());

        [Authorize]
        [HttpPut]
        [Route("update/[action]")]
        public ActionResult<OrderInfo> AddOrderAdmin() => Ok(new OrderInfo
        {
            NotExecutedVolume = 0,
            Price = 0,
            StockID = Guid.Empty,
            Value = 0,
            Volume = 0,
        });

    }
}
