using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.SignalR;
using Microsoft.CodeAnalysis;
using System;
using System.Threading.Tasks;
using System.Timers;
using System.Diagnostics.Eventing.Reader;
using Services;
using DataAccess;
using DM.Models;
using BM;
using Microsoft.EntityFrameworkCore.Metadata.Conventions;

namespace Hubs
{
    // [Authorize]
    public class TradeHub : Hub
    {
        private static readonly Dictionary<int, string> MasterIdToConnectionId = [];
        private readonly IRepository<User> _userRepository;
        private readonly UserFinancialService _userFinancialService;
        private readonly UserPortfolioService _userPortfolioService;
        private readonly OrderService _orderService;
        private readonly TransactionService _transactionService;
        private readonly JwtService _jwtService;
        private readonly HubConnectionMapperService _hubConnectionMappingService;
        private readonly StockService _stockService;


        public TradeHub(IRepository<User> userRepository,
            UserFinancialService userFinancialService,
            UserPortfolioService userPortfolioService,
            OrderService orderService, TransactionService transactionService, 
            JwtService jwtService,
            HubConnectionMapperService hubConnectionMappingService,
            StockService stockService)
        {
            _userRepository = userRepository;
            _userFinancialService = userFinancialService;
            _userPortfolioService = userPortfolioService;
            _orderService = orderService;
            _transactionService = transactionService;
            _jwtService = jwtService;
            _hubConnectionMappingService = hubConnectionMappingService;
            _stockService = stockService;
        }

        public async void InitializeConnection(string token)
        {
            try
            {
                var connectionId = Context.ConnectionId;

                var user = _jwtService.GetUserFromToken(token);
                if (user == null)
                {
                    await Clients.Caller.SendAsync("UserNotFound", "User ID Not Found");
                    Context.Abort(); // Disconnects the user that is not found
                    return;
                }

                _hubConnectionMappingService.AddConnection(user.ID, connectionId);

                var allStocksList = _stockService.GetStocksList();
                var allStocksResponse = new List<StockResponse>();
                foreach (var stock in allStocksList)
                {
                    allStocksResponse.Add(ConvertModelService.ToDes<Stock, StockResponse>(stock));
                }

                await Clients.Caller.SendAsync("InitializeConnection", allStocksResponse);
            }
            catch { }
        }

        public override Task OnDisconnectedAsync(Exception exception)
        {
            try
            {
                var connectionId = Context.ConnectionId;
                _ = _hubConnectionMappingService.RemoveConnection(connectionId);

                return base.OnDisconnectedAsync(exception);
            }
            catch 
            {
                return base.OnDisconnectedAsync(exception);
            }
        }

        public async Task GetFirstPageData(string token, Guid stockID)
        {
            try
            {
                var user = _jwtService.GetUserFromToken(token);
                if (user == null)
                {
                    await Clients.Caller.SendAsync("UserNotFound", "User ID Not Found");
                    Context.Abort(); // Disconnects the user that is not found
                    return;
                }

                //var username = User?.Identity?.Name;
                //var user = _userRepository.FirstOrDefault(u => u.ID == userID && u.IsVisible == true);
                //if (user == null)
                //{
                //    await Clients.Caller.SendAsync("UserNotFound", "User ID Not Found");
                //    return;
                //}

                var userFinancialInfo = _userFinancialService.GetUserFinancial(user!.ID);
                var userFinancialInfoResponse = ConvertModelService.ToDes<UserFinancial, UserFinancialInfo>(userFinancialInfo);

                var userPortfolioInfo = _userPortfolioService.GetUserPortfolio(user.ID, stockID);
                UserPortfolioInfo? userPortfolioInfoResponse;
                if (userPortfolioInfo == null)
                {
                    userPortfolioInfoResponse = null;
                }
                userPortfolioInfoResponse = ConvertModelService.ToDes<UserPortfolio, UserPortfolioInfo>(userPortfolioInfo!);


                var top20BuyOrders = _orderService.GetOrders(stockID: stockID, orderSide: Variables.Enums.OrderSide.Buy, 
                    numberOfOrders: 20, 
                    isActive: true);
                var top20BuyOrderResponse = new List<OrderInfo>();
                foreach (var order in top20BuyOrders)
                {
                    top20BuyOrderResponse.Add(ConvertModelService.ToDes<Order, OrderInfo>(order));
                }

                var top20SellOrders = _orderService.GetOrders(stockID: stockID, orderSide: Variables.Enums.OrderSide.Sell,
                    numberOfOrders: 20,
                    isActive: true);
                var top20SellOrderResponse = new List<OrderInfo>();
                foreach (var order in top20SellOrders)
                {
                    top20SellOrderResponse.Add(ConvertModelService.ToDes<Order, OrderInfo>(order));
                }

                var recentTransactions = _transactionService.GetTopNTransactions(stockID, 20);
                var recentTransactionsResponse = new List<TransactionInfo>();
                foreach (var transaction in recentTransactions)
                {
                    recentTransactionsResponse.Add(ConvertModelService.ToDes<Transaction, TransactionInfo>(transaction));
                }

                var userOpenOrders = _orderService.UserOpenOrdersList(user!.ID);
                var userOpenOrdersResponse = new List<OrderInfo>();
                foreach (var order in userOpenOrders)
                {
                    userOpenOrdersResponse.Add(ConvertModelService.ToDes<Order, OrderInfo>(order));
                }

                var firstOpenData = new FirstOpen
                {
                    UserFinancialInfo = userFinancialInfoResponse,
                    UserPortfolioInfo = userPortfolioInfoResponse,
                    HeaderInfo = new HeaderInfo
                    {
                        // Add all header info here.
                    },
                    OpenBuyOrders = top20BuyOrderResponse,
                    OpenSellOrders = top20SellOrderResponse,
                    RecentTransactions = recentTransactionsResponse,
                    UserOpenOrders = userOpenOrdersResponse,
                    UserOrdersHistory = []
                };

                await Clients.Caller.SendAsync("FirstPageData", firstOpenData);
            }
            catch (Exception ex)
            {
                await Clients.Caller.SendAsync("FirstPageData", "Error:", ex.Message);
            }
        }
    }
}