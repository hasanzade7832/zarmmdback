using DataAccess;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using static System.Runtime.InteropServices.JavaScript.JSType;
using DM.Models;
using BM;
using Services;
using Microsoft.VisualStudio.Web.CodeGenerators.Mvc.Templates.BlazorIdentity.Pages;
using Azure.Core;
using Microsoft.EntityFrameworkCore;
using NuGet.Protocol.Plugins;
using Variables;
using Azure;
using Microsoft.AspNetCore.Authorization;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.AspNetCore.SignalR;
using Hubs;
using System.Net;
using DM;
using Microsoft.Data.SqlClient;


namespace StockApiGTC.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class OrderController : Controller
    {
        private readonly IRepository<Order> _orderRepository;
        private readonly IRepository<User> _userRepository;

        private readonly OrderService _orderService;
        private readonly UserFinancialService _userFinancialService;
        private readonly UserPortfolioService _userPortfolioService;
        private readonly TransactionService _transactionService;
        private readonly StockService _stockService;
        private readonly AppSettingService _appSettingService;
        private readonly StoreService _storeService;


        //private readonly IHubContext<TradeHub> _hubContext;
        private readonly HubsService<TradeHub> _tradeHubService;
        private readonly HubsService<StoreHub> _storeHubService;

        public OrderController(IRepository<Order> orderRepository, IRepository<User> userRepository, 
            OrderService orderService,
            UserFinancialService userFinancialService,
            UserPortfolioService userPortfolioService,
            TransactionService transactionService, 
            StockService stockService,
            AppSettingService appSettingService,
            StoreService storeService,
            HubsService<TradeHub> tradeHubService,
            HubsService<StoreHub> storeHubService
            )
        {
            _orderRepository = orderRepository;
            _userRepository = userRepository;

            _orderService = orderService;
            _userFinancialService = userFinancialService;
            _userPortfolioService = userPortfolioService;
            _transactionService = transactionService;
            _stockService = stockService;
            _appSettingService = appSettingService;
            _storeService = storeService;
            _tradeHubService = tradeHubService;
            _storeHubService = storeHubService;

        }

        [Authorize]
        [HttpGet]
        [Route("[action]")]
        public ActionResult<List<OrderInfo>> GetUserOpenOrders()
        {
            try
            {
                var username = User?.Identity?.Name;
                var user = _userRepository.FirstOrDefault(u => u.MobileNumber == username && u.IsVisible == true);

                var userOrdersList = _orderService.UserOpenOrdersList(user!.ID);

                var responseOrdersList = new List<OrderInfo>();

                if (userOrdersList == null || userOrdersList.Count == 0)
                {
                    return responseOrdersList;
                }

                foreach (var userOrder in userOrdersList)
                {
                    responseOrdersList.Add(ConvertModelService.ToDes<Order, OrderInfo>(userOrder));
                }

                return Ok(responseOrdersList);

            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [Authorize]
        [HttpPost]
        [Route("[action]")]
        public async Task<ActionResult<PagedResult<OrderInfo>>> GetPagedUserOpenOrders(PageRequest request)
        {
            try
            {
                var username = User?.Identity?.Name;
                var user = _userRepository.FirstOrDefault(u => u.MobileNumber == username && u.IsVisible == true);

                var pagedOrders = await _orderService.GetPagedUserOpenOrdersListAsync(user!.ID, request.Page, request.PageSize, request.CancellationToken);

                var responseItems = pagedOrders.Items
                    .Select(order => ConvertModelService.ToDes<Order, OrderInfo>(order))
                    .ToList();

                var response = new PagedResult<OrderInfo>
                {
                    Items = responseItems,
                    TotalCount = pagedOrders.TotalCount,
                    Page = pagedOrders.Page,
                    PageSize = pagedOrders.PageSize
                };

                return Ok(response);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [Authorize]
        [HttpGet]
        [Route("[action]")]
        public ActionResult<List<OrderInfo>> GetUserOrdersHistory()
        {
            try
            {
                var username = User?.Identity?.Name;
                var user = _userRepository.FirstOrDefault(u => u.MobileNumber == username && u.IsVisible == true);

                var userOrdersList = _orderService.UserOrdersList(user!.ID);

                var responseOrdersList = new List<OrderInfo>();

                if (userOrdersList == null || userOrdersList.Count == 0)
                {
                    return responseOrdersList;
                }

                foreach (var userOrder in userOrdersList)
                {
                    responseOrdersList.Add(ConvertModelService.ToDes<Order, OrderInfo>(userOrder));
                }

                return Ok(responseOrdersList);

            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [Authorize]
        [HttpPost]
        [Route("[action]")]
        public async Task<ActionResult<PagedResult<OrderInfo>>> GetPagedUserOrdersHistory(PageRequest request)
        {
            try
            {
                var username = User?.Identity?.Name;
                var user = _userRepository.FirstOrDefault(u => u.MobileNumber == username && u.IsVisible == true);

                var pagedOrders = await _orderService.GetPagedUserOrdersListAsync(user!.ID, request.Page, request.PageSize, request.CancellationToken);

                var responseItems = pagedOrders.Items
                    .Select(order => ConvertModelService.ToDes<Order, OrderInfo>(order))
                    .ToList();

                var response = new PagedResult<OrderInfo>
                {
                    Items = responseItems,
                    TotalCount = pagedOrders.TotalCount,
                    Page = pagedOrders.Page,
                    PageSize = pagedOrders.PageSize
                };

                return Ok(response);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [Authorize]
        [HttpPost]
        [Route("[action]")]
        public ActionResult<OrderInfo> GetOrderInfo(GetOrderInfoRequest requst)
        {
            try
            {
                var username = User?.Identity?.Name;
                var user = _userRepository.FirstOrDefault(u => u.MobileNumber == username && u.IsVisible == true);

                var order = _orderService.GetOrderInfo(requst.OrderID);

                var response = ConvertModelService.ToDes<Order, OrderInfo>(order);

                return Ok(response);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [Authorize]
        [HttpPost]
        [Route("[action]")]
        public ActionResult<OrderInfo> AddOrder(AddOrder request)
        {
            try
            {
                var username = User?.Identity?.Name;
                var user = _userRepository.FirstOrDefault(u => u.MobileNumber == username && u.IsVisible == true);

                var appSetting = _appSettingService.GetSetting();
                if (appSetting != null && appSetting.MarketStatus == false)
                {
                    return BadRequest("Market is closed");
                }


                if (request.Price == 0)
                {
                    return BadRequest("Order price can not be 0");
                }

                if (request.Volume == 0)
                {
                    return BadRequest("Order volume can not be 0");
                }

                var orderStock = _stockService.GetStock(request.StockID);
                if (request.Price > orderStock.MaxPrice || request.Price < orderStock.MinPrice)
                {
                    return BadRequest("Price must be between stock min and max price");
                }

                var userFinancial = _userFinancialService.GetUserFinancial(user!.ID);
                var userPortfolio = _userPortfolioService.GetUserPortfolio(user!.ID, request.StockID, true)!;

                var performedOrders = _orderService.PerformAddingOrder(user, request, userFinancial, userPortfolio);

                if (performedOrders != null 
                    && performedOrders.TryGetValue("buyOrder", out Order? buyOrder) 
                    && performedOrders.TryGetValue("sellOrder", out Order? sellOrder))
                {
                    _transactionService.AddTransaction(buyOrder.ID, sellOrder.ID);
                }


                _ = _tradeHubService.SendToUser(user!.ID, "UpdateUserFinancial",
                        ConvertModelService.ToDes<UserFinancial, UserFinancialInfo>(userFinancial));

                _ = _tradeHubService.SendToUser(user!.ID, "UpdateUserPortfolio",
                        ConvertModelService.ToDes<UserPortfolio, UserPortfolioInfo>(userPortfolio));

                _ = _tradeHubService.SendToAll("UpdateStock", ConvertModelService.ToDes<Stock, StockResponse>(performedOrders!["addedOrder"].Stock!));


                // Broadcasting Updates
                var updatedBuyList = _orderService.GetOrders(stockID: request.StockID, 
                    orderSide: Variables.Enums.OrderSide.Buy, 
                    numberOfOrders: 20,
                    isActive: true);
                var updatedTop20Buy = new List<OrderInfo>();
                foreach (var order in updatedBuyList)
                {
                    updatedTop20Buy.Add(ConvertModelService.ToDes<Order, OrderInfo>(order));
                }

                var updatedSellList = _orderService.GetOrders(stockID: request.StockID,
                    orderSide: Variables.Enums.OrderSide.Sell,
                    numberOfOrders: 20,
                    isActive: true);
                var updatedTop20Sell = new List<OrderInfo>();
                foreach (var order in updatedSellList)
                {
                    updatedTop20Sell.Add(ConvertModelService.ToDes<Order, OrderInfo>(order));
                }

                var hubResponse = new UpdateBuySellLists
                {
                    OpenBuyOrders = updatedTop20Buy,
                    OpenSellOrders = updatedTop20Sell
                };
                _ = _tradeHubService.SendToAll("UpdateBuySellLists", hubResponse);

                var userOpenOrders = _orderService.UserOpenOrdersList(user!.ID);
                var userOpenOrdersResponse = new List<OrderInfo>();
                foreach (var order in userOpenOrders)
                {
                    userOpenOrdersResponse.Add(ConvertModelService.ToDes<Order, OrderInfo>(order));
                }
                _ = _tradeHubService.SendToAll("UpdateUserOpenOrdersList", userOpenOrdersResponse);

                var userFinancialInfo = _userFinancialService.GetUserFinancial(user!.ID);
                var userFinancialInfoResponse = ConvertModelService.ToDes<UserFinancial, UserFinancialInfo>(userFinancialInfo);
                _ = _tradeHubService.SendToUser(userFinancialInfo.UserID ?? Guid.Empty, "UpdateUserFinancial", userOpenOrdersResponse);

                var userPortfolioInfo = _userPortfolioService.GetUserPortfolio(user.ID, request.StockID);
                UserPortfolioInfo? userPortfolioInfoResponse;
                if (userPortfolioInfo == null)
                {
                    userPortfolioInfoResponse = null;
                }
                else
                {
                    userPortfolioInfoResponse = ConvertModelService.ToDes<UserPortfolio, UserPortfolioInfo>(userPortfolioInfo!);
                    _ = _tradeHubService.SendToUser(userPortfolioInfo.UserID ?? Guid.Empty, "UpdateUserPortfolio", userPortfolioInfoResponse);
                }

                var updatedRecentTransactionsList = _transactionService.GetTopNTransactions(request.StockID, 20);
                var updatedRecentTransactions = new List<TransactionInfo>();
                foreach (var transactions in updatedRecentTransactionsList)
                {
                    updatedRecentTransactions.Add(ConvertModelService.ToDes<Transaction, TransactionInfo>(transactions));
                }
                _ = _tradeHubService.SendToAll("UpdateRecentTransactionsList", updatedRecentTransactions);


                var addedOrder = _orderRepository.FirstOrDefault(or => or.ID == performedOrders["addedOrder"].ID)!;

                var response = ConvertModelService.ToDes<Order, OrderInfo>(addedOrder!);
                return Ok(response);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [Authorize]
        [HttpPost]
        [Route("[action]")]
        public ActionResult<OrderInfo> EditOrder(EditOrder request)
        {
            try
            {
                var username = User?.Identity?.Name;
                var user = _userRepository.FirstOrDefault(u => u.MobileNumber == username && u.IsVisible == true);

                var appSetting = _appSettingService.GetSetting();
                if (appSetting != null && appSetting.MarketStatus == false)
                {
                    return BadRequest("Market is closed");
                }

                if (request.Price == 0)
                {
                    return BadRequest("Order price can not be 0");
                }

                if (request.Volume == 0)
                {
                    return BadRequest("Order volume can not be 0");
                }

                var orderStock = _stockService.GetStock(request.StockID);
                if (request.Price > orderStock.MaxPrice || request.Price < orderStock.MinPrice)
                {
                    return BadRequest("Price must be between stock min and max price");
                }

                var userFinancial = _userFinancialService.GetUserFinancial(user!.ID);
                var userPortfolio = _userPortfolioService.GetUserPortfolio(user!.ID, request.StockID, true)!;

                var order = _orderService.EditOrder(user, request, userFinancial, userPortfolio);

                var response = ConvertModelService.ToDes<Order, OrderInfo>(order);

                return Ok(response);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [Authorize]
        [HttpPost]
        [Route("[action]")]
        public ActionResult<OrderInfo> CancelOrder(GetOrderInfoRequest requst)
        {
            try
            {
                var username = User?.Identity?.Name;
                var user = _userRepository.FirstOrDefault(u => u.MobileNumber == username && u.IsVisible == true);

                var order = _orderService.CancelOrder(requst.OrderID);

                var response = ConvertModelService.ToDes<Order, OrderInfo>(order);

                // Broadcast Open Orders
                // Broadcast User Open Orders

                var top20BuyOrders = _orderService.GetOrders(stockID: order.StockID,
                    orderSide: Variables.Enums.OrderSide.Buy,
                    numberOfOrders: 20,
                    isActive: true);
                var top20BuyOrderResponse = new List<OrderInfo>();
                foreach (var buyOrder in top20BuyOrders)
                {
                    top20BuyOrderResponse.Add(ConvertModelService.ToDes<Order, OrderInfo>(buyOrder));
                }

                var top20SellOrders = _orderService.GetOrders(stockID: order.StockID,
                    orderSide: Variables.Enums.OrderSide.Buy,
                    numberOfOrders: 20,
                    isActive: true);
                var top20SellOrderResponse = new List<OrderInfo>();
                foreach (var sellOrder in top20SellOrders)
                {
                    top20SellOrderResponse.Add(ConvertModelService.ToDes<Order, OrderInfo>(sellOrder));
                }
                var updatedBuySellOrdersList = new UpdateBuySellLists
                {
                    OpenBuyOrders = top20BuyOrderResponse,
                    OpenSellOrders = top20SellOrderResponse
                };
                _ = _tradeHubService.SendToAll("UpdateBuySellLists", updatedBuySellOrdersList);

                var userOpenOrders = _orderService.UserOpenOrdersList(user!.ID);
                var userOpenOrdersResponse = new List<OrderInfo>();
                foreach (var orders in userOpenOrders)
                {
                    userOpenOrdersResponse.Add(ConvertModelService.ToDes<Order, OrderInfo>(order));
                }
                _ = _tradeHubService.SendToUser(user.ID, "UpdateUserOpenOrdersList", userOpenOrdersResponse);

                return Ok(response);
            } 
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }


        [Authorize]
        [HttpPost]
        [Route("EasyTrade/[action]")]
        public ActionResult<OrderInfo> ETAddOrder(AddOrder request)
        {
            try
            {
                var username = User?.Identity?.Name;
                var user = _userRepository.FirstOrDefault(u => u.MobileNumber == username && u.IsVisible == true);

                var store = _storeService.GetStore();
                if (store.Status != Enums.StoreStatus.Online)
                {
                    return BadRequest("Store is Offline");
                }

                if (request.Price == 0)
                {
                    return BadRequest("Order price can not be 0");
                }

                if (request.Volume == 0)
                {
                    return BadRequest("Order volume can not be 0");
                }

                var orderStock = _stockService.GetStock(request.StockID);
                if (request.Price > orderStock.MaxPrice || request.Price < orderStock.MinPrice)
                {
                    return BadRequest("Price must be between stock min and max price");
                }

                if (request.OrderSide == Enums.OrderSide.Buy &&
                    request.Volume > orderStock.Balance)
                {
                    return BadRequest("Store stock balance in not enough");
                }

                
                var userFinancial = _userFinancialService.GetUserFinancial(user!.ID);
                var userPortfolio = _userPortfolioService.GetUserPortfolio(user!.ID, orderStock.ID, true)!;

                if (request.OrderSide == Enums.OrderSide.Sell &&
                    userPortfolio!.Volume - userPortfolio.BlockedVolume < request.Volume)
                {
                    return BadRequest("User stock balance in not enough");
                }


                var performedOrder = _orderService.ETPerformAddingOrder(user, request, userFinancial, userPortfolio);


                //AutoMode: Accept
                if (performedOrder != null
                    && performedOrder.TryGetValue("addedOrder", out Order? addedOrder)
                    && orderStock.Mode == Enums.AutoMode.AutoAccept)
                {
                    _transactionService.ET_AddTransaction(addedOrder.ID);

                    var stocksList = _stockService.GetStocksList();

                    var responseStocksListAdmin = new List<StockResponseAdmin>();
                    var responseStocksListClient = new List<StockResponseClient>();

                    if (stocksList == null || stocksList.Count == 0)
                    {
                        _ = _storeHubService.SendToAllAdmins("UpdateStocksListAdmin", responseStocksListAdmin);
                        _ = _storeHubService.SendToAllRegularUsers("UpdateStocksListClient", responseStocksListClient);
                    }

                    foreach (var stock in stocksList!)
                    {
                        responseStocksListAdmin.Add(ConvertModelService.ToDes<Stock, StockResponseAdmin>(stock));

                        var stockForResponse = ConvertModelService.ToDes<Stock, StockResponseClient>(stock);
                        stockForResponse.BuyPrice = (double)(stock.Price - stock.DiffBuyPrice ?? 0);
                        stockForResponse.SellPrice = (double)(stock.Price + stock.DiffSellPrice ?? 0);
                        responseStocksListClient.Add(stockForResponse);
                    }

                    _ = _storeHubService.SendToAllAdmins("UpdateStocksListAdmin",
                        new StoreGetFirstPageDataAdminResponse { Stocks = responseStocksListAdmin, StoreStatus = store.Status });

                    _ = _storeHubService.SendToAllRegularUsers("UpdateStocksListClient",
                        new StoreGetFirstPageDataClientResponse { Stocks = responseStocksListClient, StoreStatus = store.Status });

                    //userFinancial = _userFinancialService.GetUserFinancial(user!.ID);
                    //var userPortfoliosAccept = _userPortfolioService.GetUserPortfolios(user!.ID)!;
                    //var userPortfolioListResponseAccept = new List<UserPortfolioInfo>();

                    //foreach (var userPort in userPortfoliosAccept)
                    //{
                    //    var stockForResponse = ConvertModelService.ToDes<UserPortfolio, UserPortfolioInfo>(userPort!);
                    //    stockForResponse.StockName = _stockService.GetStock(userPort!.StockID ?? Guid.Empty).Name;
                    //    userPortfolioListResponseAccept.Add(stockForResponse);
                    //}

                    //_ = _storeHubService.SendToUser(user!.ID, "UpdateUserFinancial",
                    //       ConvertModelService.ToDes<UserFinancial, UserFinancialInfo>(userFinancial));

                    //_ = _storeHubService.SendToUser(user!.ID, "UpdateUserPortfolio", userPortfolioListResponseAccept);
                }

                //var userPortfolios = _userPortfolioService.GetUserPortfolios(user!.ID)!;
                //var userPortfolioListResponse = new List<UserPortfolioInfo>();

                //AutoMode: Reject
                if (performedOrder != null
                                    && performedOrder.TryGetValue("addedOrder", out Order? rejectedAddedOrder)
                                    && orderStock.Mode == Enums.AutoMode.AutoReject)
                {
                    var orderInfo = ConvertModelService.ToDes<Order, OrderInfo>(rejectedAddedOrder);
                    _orderService.RejectOrder(orderInfo);


                    //foreach (var userPort in userPortfolios)
                    //{
                    //    var stockForResponse = ConvertModelService.ToDes<UserPortfolio, UserPortfolioInfo>(userPort!);
                    //    stockForResponse.StockName = _stockService.GetStock(userPort!.StockID ?? Guid.Empty).Name;
                    //    userPortfolioListResponse.Add(stockForResponse) ;

                    //    //new UserPortfolioInfo
                    //    //{
                    //    //    BlockedVolume = userPort.BlockedVolume,
                    //    //    StockID = userPort.StockID,
                    //    //    Volume = userPort.Volume,
                    //    //    StockName = _stockService.GetStock(userPort.StockID ?? Guid.Empty).Name,
                    //    //}
                    //}

                    //if (request.OrderSide == Enums.OrderSide.Sell &&
                    //    request.Volume > (userPortfolio.Volume - userPortfolio.BlockedVolume))
                    //{
                    //    return BadRequest("User volume in not enough");
                    //}


                    //userFinancial = _userFinancialService.GetUserFinancial(user!.ID);

                    //_ = _storeHubService.SendToUser(user!.ID, "UpdateUserFinancial",
                    //       ConvertModelService.ToDes<UserFinancial, UserFinancialInfo>(userFinancial));

                    //_ = _storeHubService.SendToUser(user!.ID, "UpdateUserPortfolio", userPortfolioListResponse);
                }


                var userPortfolios = _userPortfolioService.GetUserPortfolios(user!.ID)!;
                var userPortfolioListResponse = new List<UserPortfolioInfo>();

                foreach (var userPort in userPortfolios)
                {
                    var stockForResponse = ConvertModelService.ToDes<UserPortfolio, UserPortfolioInfo>(userPort!);
                    stockForResponse.StockName = _stockService.GetStock(userPort!.StockID ?? Guid.Empty).Name;
                    userPortfolioListResponse.Add(stockForResponse);

                    //new UserPortfolioInfo
                    //{
                    //    BlockedVolume = userPort.BlockedVolume,
                    //    StockID = userPort.StockID,
                    //    Volume = userPort.Volume,
                    //    StockName = _stockService.GetStock(userPort.StockID ?? Guid.Empty).Name,
                    //}
                }


                _ = _storeHubService.SendToUser(user!.ID, "UpdateUserFinancial",
                        ConvertModelService.ToDes<UserFinancial, UserFinancialInfo>(userFinancial));

                _ = _storeHubService.SendToUser(user!.ID, "UpdateUserPortfolio", userPortfolioListResponse);


                var storeOrdersClient = _orderService.GetStoreOrders(userID: user.ID);
                //var storeOrdersAdmin = _orderService.GetStoreOrders();

                //var storeOrdersResponseAdmin = new List<OrderInfo>();


                var storeOrdersResponseClient = new List<OrderInfo>();
                foreach (var order in storeOrdersClient)
                {
                    storeOrdersResponseClient.Add(ConvertModelService.ToDes<Order, OrderInfo>(order));
                }

                _ = _storeHubService.SendToUser(user.ID, "UpdateStoreOrdersClient", storeOrdersResponseClient);

                _ = _storeHubService.SendToAllAdmins("UpdateStoreOrdersAdmin", storeOrdersResponseClient);



                //send orders list to admin



                // Broadcasting Updates
                //var updatedBuyList = _orderService.GetOrders(stockID: request.StockID,
                //    orderSide: Variables.Enums.OrderSide.Buy,
                //    numberOfOrders: 20,
                //    isActive: true);
                //var updatedTop20Buy = new List<OrderInfo>();
                //foreach (var order in updatedBuyList)
                //{
                //    updatedTop20Buy.Add(ConvertModelService.ToDes<Order, OrderInfo>(order));
                //}

                //var updatedSellList = _orderService.GetOrders(stockID: request.StockID,
                //    orderSide: Variables.Enums.OrderSide.Sell,
                //    numberOfOrders: 20,
                //    isActive: true);
                //var updatedTop20Sell = new List<OrderInfo>();
                //foreach (var order in updatedSellList)
                //{
                //    updatedTop20Sell.Add(ConvertModelService.ToDes<Order, OrderInfo>(order));
                //}

                //var hubResponse = new UpdateBuySellLists
                //{
                //    OpenBuyOrders = updatedTop20Buy,
                //    OpenSellOrders = updatedTop20Sell
                //};
                //_ = _tradeHubService.SendToAll("UpdateBuySellLists", hubResponse);

                //var userOpenOrders = _orderService.UserOpenOrdersList(user!.ID);
                //var userOpenOrdersResponse = new List<OrderInfo>();
                //foreach (var order in userOpenOrders)
                //{
                //    userOpenOrdersResponse.Add(ConvertModelService.ToDes<Order, OrderInfo>(order));
                //}
                //_ = _tradeHubService.SendToAll("UpdateUserOpenOrdersList", userOpenOrdersResponse);

                //var userFinancialInfo = _userFinancialService.GetUserFinancial(user!.ID);
                //var userFinancialInfoResponse = ConvertModelService.ToDes<UserFinancial, UserFinancialInfo>(userFinancialInfo);
                //_ = _tradeHubService.SendToUser(userFinancialInfo.UserID ?? Guid.Empty, "UpdateUserFinancial", userOpenOrdersResponse);

                //var userPortfolioInfo = _userPortfolioService.GetUserPortfolio(user.ID, request.StockID);
                //UserPortfolioInfo? userPortfolioInfoResponse;
                //if (userPortfolioInfo == null)
                //{
                //    userPortfolioInfoResponse = null;
                //}
                //else
                //{
                //    userPortfolioInfoResponse = ConvertModelService.ToDes<UserPortfolio, UserPortfolioInfo>(userPortfolioInfo!);
                //    _ = _tradeHubService.SendToUser(userPortfolioInfo.UserID ?? Guid.Empty, "UpdateUserPortfolio", userPortfolioInfoResponse);
                //}

                //var updatedRecentTransactionsList = _transactionService.GetTopNTransactions(request.StockID, 20);
                //var updatedRecentTransactions = new List<TransactionInfo>();
                //foreach (var transactions in updatedRecentTransactionsList)
                //{
                //    updatedRecentTransactions.Add(ConvertModelService.ToDes<Transaction, TransactionInfo>(transactions));
                //}
                //_ = _tradeHubService.SendToAll("UpdateRecentTransactionsList", updatedRecentTransactions);


                addedOrder = _orderRepository.FirstOrDefault(or => or.ID == performedOrder["addedOrder"].ID)!;


                var response = ConvertModelService.ToDes<Order, OrderInfo>(addedOrder!);

                _ = _storeHubService.SendToAllAdmins("AddOrderAdmin", response);

                return Ok(response);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

    }
}
