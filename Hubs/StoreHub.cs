using Microsoft.AspNetCore.SignalR;
using Services;
using DataAccess;
using DM.Models;
using BM;
using Variables;
using static Variables.Enums;

namespace Hubs
{
    public class StoreHub : Hub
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
        private readonly StoreService _storeService;
        private readonly GroupService _groupService;

        private readonly HubsService<StoreHub> _storeHubService;



        public StoreHub(IRepository<User> userRepository,
            UserFinancialService userFinancialService,
            UserPortfolioService userPortfolioService,
            OrderService orderService, TransactionService transactionService,
            JwtService jwtService,
            HubConnectionMapperService hubConnectionMappingService,
            StockService stockService,
            StoreService storeService,
            GroupService groupService,

            HubsService<StoreHub> storeHubService

            )
        {
            _userRepository = userRepository;
            _userFinancialService = userFinancialService;
            _userPortfolioService = userPortfolioService;
            _orderService = orderService;
            _transactionService = transactionService;
            _jwtService = jwtService;
            _hubConnectionMappingService = hubConnectionMappingService;
            _stockService = stockService;
            _storeService = storeService;
            _storeHubService = storeHubService;
            _groupService = groupService;
        }

        public async void InitializeConnection(string token)
        {
            try
            {
                var connectionId = Context.ConnectionId;

                var user = _jwtService.GetUserFromToken(token);
                if (user == null)
                {
                    await Clients.Caller.SendAsync("ErrorOnStoreHub", "User ID Not Found");
                    Context.Abort(); // Disconnects the user that is not found
                    return;
                }

                _hubConnectionMappingService.AddConnection(user.ID, connectionId);

                var allStocksList = _stockService.GetStocksList();
                var allStocksResponse = new List<StockResponseAdmin>();
                foreach (var stock in allStocksList)
                {
                    allStocksResponse.Add(ConvertModelService.ToDes<Stock, StockResponseAdmin>(stock));
                }



                var userFinancial = _userFinancialService.GetUserFinancial(user!.ID);

                var userPortfolios = _userPortfolioService.GetUserPortfolios(user!.ID)!;
                var userPortfolioListResponse = new List<UserPortfolioInfo>();

                foreach (var userPort in userPortfolios)
                {
                    var stockForResponse = ConvertModelService.ToDes<UserPortfolio, UserPortfolioInfo>(userPort!);
                    stockForResponse.StockName = _stockService.GetStock(userPort!.StockID ?? Guid.Empty).Name;
                    userPortfolioListResponse.Add(stockForResponse);
                }

                _ = _storeHubService.SendToUser(user!.ID, "UpdateUserFinancial",
                        ConvertModelService.ToDes<UserFinancial, UserFinancialInfo>(userFinancial));

                _ = _storeHubService.SendToUser(user!.ID, "UpdateUserPortfolio", userPortfolioListResponse);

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

		public async Task GetFirstPageDataAdmin(string token)
		{
			try
			{
				var user = _jwtService.GetUserFromToken(token);
				if (user == null)
				{
					await Clients.Caller.SendAsync("ErrorOnStoreHub", "User ID Not Found");
					Context.Abort(); // Disconnects the user that is not found
					return;
				}

				if (user!.Type != Enums.UserType.Admin)
				{
					await Clients.Caller.SendAsync("ErrorOnStoreHub", "Access denied");
					return;
				}

				var store = _storeService.GetStore();
				if (store == null)
				{
					await Clients.Caller.SendAsync("ErrorOnStoreHub", "Store not found. Please create a store first.");
					return;
				}

				var stocksList = _stockService.GetStocksList();
				var responseStocksListAdmin = new List<StockResponseAdmin>();

				if (stocksList == null || stocksList.Count == 0)
				{
					await Clients.Caller.SendAsync("UpdateStocksListAdmin",
						new StoreGetFirstPageDataAdminResponse { Stocks = responseStocksListAdmin, StoreStatus = store.Status });
					return;
				}

				foreach (var stock in stocksList!)
				{
					responseStocksListAdmin.Add(ConvertModelService.ToDes<Stock, StockResponseAdmin>(stock));
				}


				await Clients.Caller.SendAsync("UpdateStocksListAdmin",
					new StoreGetFirstPageDataAdminResponse { Stocks = responseStocksListAdmin, StoreStatus = store.Status });
			}
			catch (Exception ex)
			{
				await Clients.Caller.SendAsync("ErrorOnStoreHub", $"Error: {ex.Message}");
			}
		}

		public async Task GetFirstPageDataClient(string token)
		{
			try
			{
				var user = _jwtService.GetUserFromToken(token);
				if (user == null)
				{
					await Clients.Caller.SendAsync("ErrorOnStoreHub", "User ID Not Found");
					Context.Abort(); // Disconnects the user that is not found
					return;
				}

				var userGroup = _groupService.GetUserGroup(user.ID);
				var responseUserGroup = ConvertModelService.ToDes<Group, GroupInfo>(userGroup);

				var store = _storeService.GetStore();
				if (store == null)
				{
					await Clients.Caller.SendAsync("ErrorOnStoreHub", "Store not found. Please create a store first.");
					return;
				}

				var stocksList = _stockService.GetStocksList();

				var responseStocksListClient = new List<StockResponseClient>();

				if (stocksList == null || stocksList.Count == 0)
				{
					await Clients.Caller.SendAsync("UpdateStocksListClient",
										new StoreGetFirstPageDataClientResponse { Stocks = responseStocksListClient, StoreStatus = store.Status, GroupInfo = responseUserGroup });
					return;
				}

				foreach (var stock in stocksList!)
				{
					var stockForResponse = ConvertModelService.ToDes<Stock, StockResponseClient>(stock);

					stockForResponse.BuyPrice = (double)(stock.Price + (stock.DiffBuyPrice ?? 0));
					stockForResponse.SellPrice = (double)(stock.Price - (stock.DiffSellPrice ?? 0));
					responseStocksListClient.Add(stockForResponse);
				}


				await Clients.Caller.SendAsync("UpdateStocksListClient",
									new StoreGetFirstPageDataClientResponse { Stocks = responseStocksListClient, StoreStatus = store.Status, GroupInfo = responseUserGroup });
			}
			catch (Exception ex)
			{
				await Clients.Caller.SendAsync("ErrorOnStoreHub", $"Error: {ex.Message}");
			}
		}


		async void BroadCastUpdatedStockToAll(Stock stock)
        {
            await _storeHubService.SendToAllAdmins("UpdateStockAdmin", ConvertModelService.ToDes<Stock, StockResponseAdmin>(stock));

            var stockForResponse = ConvertModelService.ToDes<Stock, StockResponseClient>(stock);
            stockForResponse.BuyPrice = (double)(stock.Price + (stock.DiffBuyPrice ?? 0));
            stockForResponse.SellPrice = (double)(stock.Price - (stock.DiffSellPrice ?? 0));

            await _storeHubService.SendToAll("UpdateStockClient", stockForResponse);
        }

		async void BroadCastUpdatedStocksListToAll()
		{
			var stocksList = _stockService.GetStocksList();
			var store = _storeService.GetStore();
			if (store == null)
			{
				//await Clients.Caller.SendAsync("ErrorOnStoreHub", $"Error: You must create a store first.");
				await _storeHubService.SendToAllAdmins("ErrorOnStoreHub", "Error: You must create a store first.");

				return;
			}

			var responseStocksListAdmin = new List<StockResponseAdmin>();
			var responseStocksListClient = new List<StockResponseClient>();

			if (stocksList == null || stocksList.Count == 0)
			{
				await _storeHubService.SendToAllAdmins("UpdateStocksListAdmin",
				new StoreGetFirstPageDataAdminResponse { Stocks = responseStocksListAdmin, StoreStatus = store.Status });
				await _storeHubService.SendToAllRegularUsers("UpdateStocksListClient",
				new StoreGetFirstPageDataClientResponse { Stocks = responseStocksListClient, StoreStatus = store.Status });
				return;
			}

			foreach (var stock in stocksList!)
			{
				responseStocksListAdmin.Add(ConvertModelService.ToDes<Stock, StockResponseAdmin>(stock));

				var stockForResponse = ConvertModelService.ToDes<Stock, StockResponseClient>(stock);
				stockForResponse.BuyPrice = (double)(stock.Price + (stock.DiffBuyPrice ?? 0));
				stockForResponse.SellPrice = (double)(stock.Price - (stock.DiffSellPrice ?? 0));
				responseStocksListClient.Add(stockForResponse);
			}

			await _storeHubService.SendToAllAdmins("UpdateStocksListAdmin",
				new StoreGetFirstPageDataAdminResponse { Stocks = responseStocksListAdmin, StoreStatus = store.Status });

			await _storeHubService.SendToAll("UpdateStocksListClient",
				new StoreGetFirstPageDataClientResponse { Stocks = responseStocksListClient, StoreStatus = store.Status });
		}

		public async Task AddStock(string token, StoreHubAddStock request)
        {
            try
            {
                var user = _jwtService.GetUserFromToken(token);
                if (user == null)
                {
                    await Clients.Caller.SendAsync("ErrorOnStoreHub", "User ID Not Found");
                    Context.Abort(); // Disconnects the user that is not found
                    return;
                }

                if (user!.Type != Enums.UserType.Admin)
                {
                    await Clients.Caller.SendAsync("ErrorOnStoreHub", "Access denied");
                }

                if (_storeService.GetStore() == null)
                {
                    await Clients.Caller.SendAsync("ErrorOnStoreHub", $"Error: You must create a store first.");
                    return;
                }

                var newStock = new Stock
                {
                    Name = request.Name ?? "",
                    Description = request.Description,
                    Price = request.Price ?? 0,
                    PriceStep = request.PriceStep,
                    DiffPriceStep = request.DiffPriceStep,
                    MinPrice = request.MinPrice,
                    MaxPrice = request.MaxPrice,
                    DiffBuyPrice = request.DiffBuyPrice,
                    DiffSellPrice = request.DiffSellPrice,
                    MinVoume = request.MinVoume,
                    MaxVoume = request.MaxVoume,
                    Mode = request.Mode ?? AutoMode.Normal,
                    Status = request.Status ?? StockStatus.BuyAndSell,
                    TradingMode = request.TradingMode ?? StockTradingMode.Weight,
                    UnitPriceRatio = request.UnitPriceRatio,
                    DecimalNumber = request.DecimalNumber,
                    MaxAutoMin = request.MaxAutoMin,
                    Balance = request.Balance ?? 0,
                    CommissionTomanBase = request.CommissionTomanBase,
                    CommissionGoldBase = request.CommissionGoldBase,
                    CommissionTradeBase = request.CommissionTradeBase,
                    PriceSourceID = request.PriceSourceID
                };

                var AddedStock = _stockService.AddStock(newStock);

                var response = ConvertModelService.ToDes<Stock, StockResponseAdmin>(AddedStock);

                //BroadCastUpdatedStockToAll(AddedStock);
                BroadCastUpdatedStocksListToAll();

                //await Clients.Caller.SendAsync("AddStock", response);


                //var stocksList = _stockService.GetStocksList();

                //var responseStocksListAdmin = new List<StockResponseAdmin>();
                //var responseStocksListClient = new List<StockResponseClient>();

                //if (stocksList == null || stocksList.Count == 0)
                //{
                //    await Clients.All.SendAsync("UpdateStocksListAdmin", responseStocksListAdmin);
                //    await Clients.All.SendAsync("UpdateStocksListClient", responseStocksListClient);
                //}

                //foreach (var stock in stocksList)
                //{
                //    responseStocksListAdmin.Add(ConvertModelService.ToDes<Stock, StockResponseAdmin>(stock));
                //    responseStocksListClient.Add(ConvertModelService.ToDes<Stock, StockResponseClient>(stock));
                //}

                //var store = _storeService.GetStoreStatus();

                //await Clients.All.SendAsync("UpdateStocksListAdmin", 
                //    new StoreGetFirstPageDataAdminResponse { Stocks = responseStocksListAdmin, StoreStatus = store.Status });

                //await Clients.All.SendAsync("UpdateStocksListClient", 
                //    new StoreGetFirstPageDataClientResponse { Stocks = responseStocksListClient, StoreStatus = store.Status });
            }
            catch (Exception ex)
            {
                await Clients.Caller.SendAsync("ErrorOnStoreHub", $"Error: {ex.Message}");
            }
        }

        public async Task EditStock(string token, EditStockRequest request)
        {
            try
            {
                var user = _jwtService.GetUserFromToken(token);
                if (user == null)
                {
                    await Clients.Caller.SendAsync("ErrorOnStoreHub", "User ID Not Found");
                    Context.Abort(); // Disconnects the user that is not found
                    return;
                }

                if (user!.Type != Enums.UserType.Admin)
                {
                    await Clients.Caller.SendAsync("ErrorOnStoreHub", "Access denied");
                }

                if (request.ID == null)
                {
                    await Clients.Caller.SendAsync("ErrorOnStoreHub", "ID can not be empty");

                }

                var EddittedStock = _stockService.EditStock(request);

                var response = ConvertModelService.ToDes<Stock, StockResponseAdmin>(EddittedStock);

                //await Clients.Caller.SendAsync("EditStock", EddittedStock);

                BroadCastUpdatedStockToAll(EddittedStock);
            }
            catch (Exception ex)
            {
                await Clients.All.SendAsync("ErrorOnStoreHub", $"Error: {ex.Message}");
            }
        }

        public async Task DeleteStock(string token, Guid ID)
        {
            try
            {
                var user = _jwtService.GetUserFromToken(token);
                if (user == null)
                {
                    await Clients.Caller.SendAsync("ErrorOnStoreHub", "User ID Not Found");
                    Context.Abort(); // Disconnects the user that is not found
                    return;
                }

                if (user!.Type != Enums.UserType.Admin)
                {
                    await Clients.Caller.SendAsync("ErrorOnStoreHub", "Access denied");
                }

                if (ID == null)
                {
                    await Clients.Caller.SendAsync("ErrorOnStoreHub", "Stock ID can not be empty");

                }

                var deletedStock = _stockService.DeleteStock(ID);

                var reponse = ConvertModelService.ToDes<Stock, StockResponse>(deletedStock);

                //await Clients.Caller.SendAsync("EditStock", EddittedStock);

                BroadCastUpdatedStocksListToAll();
            }
            catch (Exception ex)
            {
                await Clients.All.SendAsync("ErrorOnStoreHub", $"Error: {ex.Message}");
            }
        }

        public async Task SetStoreStatus(string token, SetStoreStatusRequest request)
        {
            try
            {
                var user = _jwtService.GetUserFromToken(token);
                if (user == null)
                {
                    await Clients.Caller.SendAsync("ErrorOnStoreHub", "User ID Not Found");
                    Context.Abort(); // Disconnects the user that is not found
                    return;
                }

                if (user!.Type != Enums.UserType.Admin)
                {
                    await Clients.Caller.SendAsync("ErrorOnStoreHub", "Access denied");
                }

                if (!Enum.IsDefined(typeof(StoreStatus), request.Status))
                {
                    await Clients.Caller.SendAsync("InvalidInput", "Invalid enum input");
                }

                var store = _storeService.SetStoreStatus(request.Status);
                await Clients.All.SendAsync("UpdateStoreStatus", new StoreInfo { Name=store.Name, AboutUs=store.AboutUs, Status=store.Status });

                //if (request.Status == StoreStatus.Offline)
                //{
                //    var store = _storeService.SetOffline();
                //    await Clients.All.SendAsync("UpdateStoreStatus", store);
                //}

                //if (request.Status == StoreStatus.Online)
                //{
                //    var store = _storeService.SetOnline();
                //    await Clients.All.SendAsync("UpdateStoreStatus", store);
                //}

                //if (request.Status == StoreStatus.Deactive)
                //{
                //    var store = _storeService.SetDeactive();
                //    await Clients.All.SendAsync("UpdateStoreStatus", store);
                //}
            }
            catch (Exception ex)
            {
                await Clients.All.SendAsync("ErrorOnStoreHub", $"Error: {ex.Message}");
            }
        }

        public async Task GetStoreOrdersAdmin(string token)
        {
            try
            {
                var user = _jwtService.GetUserFromToken(token);
                if (user == null)
                {
                    await Clients.Caller.SendAsync("ErrorOnStoreHub", "User ID Not Found");
                    Context.Abort(); // Disconnects the user that is not found
                    return;
                }

                if (user!.Type != Enums.UserType.Admin)
                {
                    await Clients.Caller.SendAsync("ErrorOnStoreHub", "Access denied");
                }

                var storeOrders = _orderService.GetStoreOrders();

                var storeOrdersResponse = new List<OrderInfo>();
                foreach (var order in storeOrders)
                {
                    storeOrdersResponse.Add(ConvertModelService.ToDes<Order, OrderInfo>(order));
                }

                await Clients.Caller.SendAsync("UpdateStoreOrdersAdmin", storeOrdersResponse);
            }
            catch (Exception ex)
            {
                await Clients.All.SendAsync("ErrorOnStoreHub", $"Error: {ex.Message}");
            }
        }

        public async Task GetStoreOrdersClient(string token)
        {
            try
            {
                var user = _jwtService.GetUserFromToken(token);
                if (user == null)
                {
                    await Clients.Caller.SendAsync("ErrorOnStoreHub", "User ID Not Found");
                    Context.Abort(); // Disconnects the user that is not found
                    return;
                }

                var storeOrders = _orderService.GetStoreOrders(userID: user.ID);

                var storeOrdersResponse = new List<OrderInfo>();
                foreach (var order in storeOrders)
                {
                    storeOrdersResponse.Add(ConvertModelService.ToDes<Order, OrderInfo>(order));
                }

                await Clients.Caller.SendAsync("UpdateStoreOrdersClient", storeOrdersResponse);
            }
            catch (Exception ex)
            {
                await Clients.All.SendAsync("ErrorOnStoreHub", $"Error: {ex.Message}");
            }
        }

        public async Task AcceptStoreOrder(string token, StoreOrderRequest request)
        {
            try
            {
                var user = _jwtService.GetUserFromToken(token);
                if (user == null)
                {
                    await Clients.Caller.SendAsync("ErrorOnStoreHub", "User ID Not Found");
                    Context.Abort(); // Disconnects the user that is not found
                    return;
                }

                if (user!.Type != Enums.UserType.Admin)
                {
                    await Clients.Caller.SendAsync("ErrorOnStoreHub", "Access denied");
                }

                var storeOrder = _orderService.GetOrderInfo(request.OrderID);

                var response = _transactionService.ET_AddTransaction(storeOrder.ID);


                var storeOrdersClient = _orderService.GetStoreOrders(userID: storeOrder.UserID);

                var storeOrdersResponseClient = new List<OrderInfo>();
                foreach (var order in storeOrdersClient)
                {
                    storeOrdersResponseClient.Add(ConvertModelService.ToDes<Order, OrderInfo>(order));
                }

                await _storeHubService.SendToUser(storeOrder.UserID ?? Guid.Empty, "UpdateStoreOrdersClient", storeOrdersResponseClient);




                var storeOrders = _orderService.GetStoreOrders();

                var storeOrdersResponse = new List<OrderInfo>();
                foreach (var order in storeOrders)
                {
                    storeOrdersResponse.Add(ConvertModelService.ToDes<Order, OrderInfo>(order));
                }

                await _storeHubService.SendToAllAdmins("UpdateStoreOrdersAdmin", storeOrdersResponse);


                var userFinancial = _userFinancialService.GetUserFinancial(user!.ID);
                var userPortfolio = _userPortfolioService.GetUserPortfolio(user!.ID, storeOrder.StockID ?? Guid.Empty, true);
                var userPortfolios = _userPortfolioService.GetUserPortfolios(user!.ID)!;

                var userPortfolioListResponse = new List<UserPortfolioInfo>();

                foreach (var userPort in userPortfolios)
                {
                    var stockForResponse = ConvertModelService.ToDes<UserPortfolio, UserPortfolioInfo>(userPort!);
                    stockForResponse.StockName = _stockService.GetStock(userPort!.StockID ?? Guid.Empty).Name;
                    userPortfolioListResponse.Add(stockForResponse);
                }

                _ = _storeHubService.SendToUser(user!.ID, "UpdateUserFinancial",
                        ConvertModelService.ToDes<UserFinancial, UserFinancialInfo>(userFinancial));

                _ = _storeHubService.SendToUser(user!.ID, "UpdateUserPortfolio", userPortfolioListResponse);


            }
            catch (Exception ex)
            {
                await Clients.All.SendAsync("ErrorOnStoreHub", $"Error: {ex.Message}");
            }
        }

        public async Task RejectStoreOrder(string token, StoreOrderRequest request)
        {
            try
            {
                var user = _jwtService.GetUserFromToken(token);
                if (user == null)
                {
                    await Clients.Caller.SendAsync("ErrorOnStoreHub", "User ID Not Found");
                    Context.Abort(); // Disconnects the user that is not found
                    return;
                }

                if (user!.Type != Enums.UserType.Admin)
                {
                    await Clients.Caller.SendAsync("ErrorOnStoreHub", "Access denied");
                }

                var storeOrder = _orderService.GetOrderInfo(request.OrderID);

                //await _storeHubService.SendToAllAdmins("UpdateOrderAdmin", storeOrder);
                var response = _transactionService.ET_AddTransaction(storeOrder.ID);


                var storeOrdersClient = _orderService.GetStoreOrders(userID: storeOrder.UserID);

                var storeOrdersResponseClient = new List<OrderInfo>();
                foreach (var order in storeOrdersClient)
                {
                    storeOrdersResponseClient.Add(ConvertModelService.ToDes<Order, OrderInfo>(order));
                }

                await _storeHubService.SendToUser(storeOrder.UserID ?? Guid.Empty, "UpdateStoreOrdersClient", storeOrdersResponseClient);


                var storeOrders = _orderService.GetStoreOrders();

                var storeOrdersResponse = new List<OrderInfo>();
                foreach (var order in storeOrders)
                {
                    storeOrdersResponse.Add(ConvertModelService.ToDes<Order, OrderInfo>(order));
                }

                await _storeHubService.SendToAllAdmins("UpdateStoreOrdersAdmin", storeOrdersResponse);

                var userFinancial = _userFinancialService.GetUserFinancial(user!.ID);
                var userPortfolio = _userPortfolioService.GetUserPortfolio(user!.ID, storeOrder.StockID ?? Guid.Empty, true);
                var userPortfolios = _userPortfolioService.GetUserPortfolios(user!.ID)!;
                var userPortfolioListResponse = new List<UserPortfolioInfo>();

                foreach (var userPort in userPortfolios)
                {
                    var stockForResponse = ConvertModelService.ToDes<UserPortfolio, UserPortfolioInfo>(userPort!);
                    stockForResponse.StockName = _stockService.GetStock(userPort!.StockID ?? Guid.Empty).Name;
                    userPortfolioListResponse.Add(stockForResponse);
                }

                _ = _storeHubService.SendToUser(user!.ID, "UpdateUserFinancial",
                        ConvertModelService.ToDes<UserFinancial, UserFinancialInfo>(userFinancial));

                _ = _storeHubService.SendToUser(user!.ID, "UpdateUserPortfolio", userPortfolioListResponse);


            }
            catch (Exception ex)
            {
                await Clients.All.SendAsync("ErrorOnStoreHub", $"Error: {ex.Message}");

            }
        }
    }
}