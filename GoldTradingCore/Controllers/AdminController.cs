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
using DM;
using StockApiGTC.Attributes;
using Hubs;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.Drawing.Printing;
using System.Threading;
namespace StockApiGTC.Controllers
{
    [ApiController]
    [AdminOnly]
    [Route("api/[controller]")]
    public class AdminController : Controller
    {
        private readonly IRepository<User> _userRepository;

        private readonly UserPortfolioService _userPortfolioService;
        private readonly StockService _stockService;
        private readonly UserFinancialService _userFinancialService;
        private readonly AppSettingService _appSettingService;
        private readonly UserService _userService;
        private readonly AdminService _adminService;
        private readonly OrderService _orderService;
        private readonly TransactionService _transactionService;
        private readonly StoreService _storeService;


        private readonly HubsService<TradeHub> _tradeHubService;

        public AdminController(
            IRepository<User> userRepository, 

            UserPortfolioService userPortfolioService,
            UserFinancialService userFinancialService,
            StockService stockService,
            HubsService<TradeHub> tradeHubService,
            AppSettingService appSettingService, 
            UserService userService,
            AdminService adminService,
            OrderService orderService,
            TransactionService transactionService,
            StoreService storeService
            )
        {
            _userRepository = userRepository;
            _userPortfolioService = userPortfolioService;
            _userFinancialService = userFinancialService;
            _stockService = stockService;
            _tradeHubService = tradeHubService;
            _appSettingService = appSettingService;
            _userService = userService;
            _adminService = adminService;
            _orderService = orderService;
            _transactionService = transactionService;
            _storeService = storeService;
        }

        [Authorize]
        [HttpPost]
        [Route("UserPortfolio/[action]")]
        public ActionResult<UserPortfolioInfo> AddVolume(AddVolumeAdmin request)
        {
            try
            {
                var username = User?.Identity?.Name;
                var user = _userRepository.FirstOrDefault(u => u.MobileNumber == username && u.IsVisible == true);
                if (user!.Type != Enums.UserType.Admin)
                {
                    return BadRequest("Access denied");
                }

                var stock = _stockService.GetStock(request.StockID);

                var userPortfolio = _userPortfolioService.AddVolume(request.UserID, request.StockID, request.Volume);

                var response = ConvertModelService.ToDes<UserPortfolio, UserPortfolioInfo>(userPortfolio);

                _ = _tradeHubService.SendToUser(request.UserID, "UpdateUserPortfolio", response);
                
                return Ok(response);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [Authorize]
        [HttpPost]
        [Route("UserFinancial/[action]")]
        public ActionResult<UserFinancialInfo> AddBalance(AddBalacnceAdmin request)
        {
            try
            {
                var username = User?.Identity?.Name;
                var user = _userRepository.FirstOrDefault(u => u.MobileNumber == username && u.IsVisible == true);
                if (user!.Type != Enums.UserType.Admin)
                {
                    return BadRequest("Access denied");
                }

                var userFinancial = _userFinancialService.AddTomanBalance(request.UserID, request.AddingBalance);

                var response = ConvertModelService.ToDes<UserFinancial, UserFinancialInfo>(userFinancial);

                _ = _tradeHubService.SendToUser(request.UserID, "UpdateUserFinancial", response);

                return Ok(response);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [Authorize]
        [HttpGet]
        [Route("Stock/[action]")]
        public ActionResult<List<StockResponse>> GetStocks()
        {
            try
            {
                var username = User?.Identity?.Name;
                var user = _userRepository.FirstOrDefault(u => u.MobileNumber == username && u.IsVisible == true);

                var stocksList = _stockService.GetStocksList();

                var responseStocksList = new List<StockResponse>();

                if (stocksList == null || stocksList.Count == 0)
                {
                    return responseStocksList;
                }

                foreach (var stock in stocksList)
                {
                    responseStocksList.Add(ConvertModelService.ToDes<Stock, StockResponse>(stock));
                }

                return Ok(responseStocksList);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [Authorize]
        [HttpPost]
        [Route("[action]")]
        public async Task<ActionResult<PagedResult<StockResponse>>> GetPagedStocks(PageRequest request)
        {
            try
            {
                var username = User?.Identity?.Name;
                var user = _userRepository.FirstOrDefault(u => u.MobileNumber == username && u.IsVisible == true);

                var pagedStocks = await _stockService.GetPagedStocksListAsync(request.Page, request.PageSize, request.CancellationToken);

                var responseItems = pagedStocks.Items
                    .Select(stock => ConvertModelService.ToDes<Stock, StockResponse>(stock))
                    .ToList();

                var response = new PagedResult<StockResponse>
                {
                    Items = responseItems,
                    TotalCount = pagedStocks.TotalCount,
                    Page = pagedStocks.Page,
                    PageSize = pagedStocks.PageSize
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
        [Route("Stock/[action]")]
        public ActionResult<StockResponse> AddStock(StockRequest request)
        {
            try
            {

                var username = User?.Identity?.Name;
                var user = _userRepository.FirstOrDefault(u => u.MobileNumber == username && u.IsVisible == true);

                if (user!.Type != Enums.UserType.Admin)
                {
                    return BadRequest("Access denied");
                }

                var newStock = new Stock
                {
                    Name = request.Name,
                    Price = request.Price,
                    CommissionGoldBase = request.CommissionGoldBase,
                    CommissionTomanBase = request.CommissionTomanBase,
                    CommissionTradeBase = request.CommissionTradeBase,
                    MinPrice = request.MinPrice,
                    MaxPrice = request.MaxPrice,
                };

                var AddedStock = _stockService.AddStock(newStock);

                var response = ConvertModelService.ToDes<Stock, StockResponse>(AddedStock);
                
                return Ok(response);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [Authorize]
        [HttpPost]
        [Route("Stock/[action]")]
        public ActionResult<StockResponse> EditStock(EditStockRequest request)
        {
            try
            {
                var username = User?.Identity?.Name;
                var user = _userRepository.FirstOrDefault(u => u.MobileNumber == username && u.IsVisible == true);
                
                if (user!.Type != Enums.UserType.Admin)
                {
                    return BadRequest("Access denied");
                }

                var editingStock = _stockService.EditStock(request);

                var response = ConvertModelService.ToDes<Stock, StockResponse>(editingStock);

                _ = _tradeHubService.SendToAll("UpdateStock", response);

                return Ok(response);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [Authorize]
        [HttpPost]
        [Route("Stock/[action]")]
        public ActionResult<StockResponse> DeleteStock(DeleteStockRequest request)
        {
            try
            {
                var username = User?.Identity?.Name;
                var user = _userRepository.FirstOrDefault(u => u.MobileNumber == username && u.IsVisible == true);

                if (user!.Type != Enums.UserType.Admin)
                {
                    BadRequest("Access denied");
                }

                var deletedStock = _stockService.DeleteStock(request.StockID);

                var reponse = ConvertModelService.ToDes<Stock, StockResponse>(deletedStock);

                return Ok(reponse);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [Authorize]
        [HttpPost]
        [Route("Market/[action]")]
        public ActionResult<AppSetting> OpenMarket()
        {
            try
            {
                var username = User?.Identity?.Name;
                var user = _userRepository.FirstOrDefault(u => u.MobileNumber == username && u.IsVisible == true);
                if (user!.Type != Enums.UserType.Admin)
                {
                    return BadRequest("Access denied");
                }

                var setting = _appSettingService.GetSetting();

                _appSettingService.OpenMarket();

                _ = _tradeHubService.SendToAll("UpdateMarketStatus", setting.MarketStatus);

                return Ok(setting);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [Authorize]
        [HttpPost]
        [Route("Market/[action]")]
        public ActionResult<AppSetting> CloseMarket()
        {
            try
            {
                var username = User?.Identity?.Name;
                var user = _userRepository.FirstOrDefault(u => u.MobileNumber == username && u.IsVisible == true);
                if (user!.Type != Enums.UserType.Admin)
                {
                    return BadRequest("Access denied");
                }

                var setting = _appSettingService.GetSetting();

                _appSettingService.CloseMarket();

                _ = _tradeHubService.SendToAll("UpdateMarketStatus", setting.MarketStatus);

                return Ok(setting);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [Authorize]
        [HttpGet]
        [Route("Acounts/[action]")]
        public ActionResult<AdminUserResponse> GetUsers()
        {
            try
            {
                var usersList = _userService.GetAllUsers();

                var usersListResponse = new List<AdminUserResponse>();
                foreach (var user in usersList)
                {
                    usersListResponse.Add(ConvertModelService.ToDes<User, AdminUserResponse>(user));
                }

                return Ok(usersListResponse);
            }

            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [Authorize]
        [HttpPost]
        [Route("Acounts/[action]")]
        public async Task<ActionResult<PagedResult<AdminUserResponse>>> GetPagedUsers(PageRequest request)
        {
            try
            {
                var pagedUsers = await _userService.GetPagedUsersAsync(request.Page, request.PageSize, request.CancellationToken);

                var responseItems = pagedUsers.Items
                    .Select(user => ConvertModelService.ToDes<User, AdminUserResponse>(user))
                    .ToList();

                var response = new PagedResult<AdminUserResponse>
                {
                    Items = responseItems,
                    TotalCount = pagedUsers.TotalCount,
                    Page = pagedUsers.Page,
                    PageSize = pagedUsers.PageSize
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
        [Route("Acounts/[action]")]
        public ActionResult<AdminUserResponse> GetAdminUsers()
        {
            try
            {
                var usersList = _userService.GetAdminUseres();

                var usersListResponse = new List<AdminUserResponse>();
                foreach (var user in usersList)
                {
                    usersListResponse.Add(ConvertModelService.ToDes<User, AdminUserResponse>(user));
                }

                return Ok(usersListResponse);
            }

            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [Authorize]
        [HttpPost]
        [Route("Acounts/[action]")]
        public async Task<ActionResult<PagedResult<AdminUserResponse>>> GetPagedAdminUsers(PageRequest request)
        {
            try
            {
                var pagedUsers = await _userService.GetPagedAdminUsersAsync(request.Page, request.PageSize, request.CancellationToken);

                var responseItems = pagedUsers.Items
                    .Select(user => ConvertModelService.ToDes<User, AdminUserResponse>(user))
                    .ToList();

                var response = new PagedResult<AdminUserResponse>
                {
                    Items = responseItems,
                    TotalCount = pagedUsers.TotalCount,
                    Page = pagedUsers.Page,
                    PageSize = pagedUsers.PageSize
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
        [Route("Acounts/[action]")]
        public ActionResult<AdminUserResponse> AddUser(AdminAddUserRequest request)
        {
            try
            {
                var user = _adminService.AddUser(request);


                _userFinancialService.InitializeUserFinancial(user.ID);

                var responseObject = ConvertModelService.ToDes<User, AdminUserResponse>(user);

                return Ok(responseObject);
            }

            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [Authorize]
        [HttpPost]
        [Route("Acounts/[action]")]
        public ActionResult<AdminUserResponse> DeleteUser(AdminDeleteUserRequest request)
        {
            try
            {
                var user = _adminService.DeleteUser(request);

                var responseObject = ConvertModelService.ToDes<User, AdminUserResponse>(user);

                return Ok(responseObject);
            }

            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [Authorize]
        [HttpPost]
        [Route("Acounts/[action]")]
        public ActionResult<AdminUserResponse> EditUser(AdminEditUserRequest request)
        {
            try
            {
                if (request.ID == null)
                {
                    return BadRequest("ID can not be empty");
                }

                var editerUser = _adminService.EditUser(request);

                var responseObject = ConvertModelService.ToDes<User, AdminUserResponse>(editerUser);

                return Ok(responseObject);
            }

            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [Authorize]
        [HttpPost]
        [Route("Acounts/[action]")]
        public ActionResult<List<OrderInfo>> GetOrders(AdminGetListRequest request)
        {
            try
            {
                List<Order> allOrdersList = [];

                if (request.StockID == null)
                {
                    allOrdersList = _orderService.GetOrders();
                }
                else
                {
                    allOrdersList = _orderService.GetOrders(request.StockID);
                }

                var ordersListResponse = new List<OrderInfo>();
                foreach (var order in allOrdersList)
                {
                    ordersListResponse.Add(ConvertModelService.ToDes<Order, OrderInfo>(order));
                }

                return Ok(ordersListResponse);
            }

            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        // Controller
        [Authorize]
        [HttpPost]
        [Route("Acounts/[action]")]
        public async Task<ActionResult<PagedResult<OrderInfo>>> GetPagedOrders(AdminGetPagedListRequest request)
        {
            try
            {
                PagedResult<Order>? pagedOrders;

                if (request.StockID == null)
                {
                    pagedOrders = await _orderService.GetPagedOrdersAsync(
                    request.PageRequest.Page,
                    request.PageRequest.PageSize,
                    request.PageRequest.CancellationToken);
                }
                else
                {
                    pagedOrders = await _orderService.GetPagedOrdersAsync(
                    request.PageRequest.Page,
                    request.PageRequest.PageSize,
                    request.PageRequest.CancellationToken,
                    request.StockID
                    );
                }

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
        [Route("Acounts/[action]")]
        public ActionResult<List<TransactionInfo>> GetTransactions(AdminGetListRequest request)
        {
            try
            {
                List<Transaction> allTransactionsList = [];

                if (request.StockID == null)
                {
                    //allTransactionsList = _transactionService.GetAllTransactions();
                    throw new Exception("Stock ID can not be null in request");
                }
                else
                {
                    allTransactionsList = _transactionService.GetTopNTransactions(request.StockID, 20);
                }

                var transactionsListResponse = new List<TransactionInfo>();
                foreach (var transaction in allTransactionsList)
                {
                    transactionsListResponse.Add(ConvertModelService.ToDes<Transaction, TransactionInfo>(transaction));
                }

                return Ok(transactionsListResponse);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [Authorize]
        [HttpPost]
        [Route("Acounts/[action]")]
        public async Task<ActionResult<PagedResult<TransactionInfo>>> GetPagedTransactions(AdminGetPagedListRequest request)
        {
            try
            {
                if (request.StockID == null)
                {
                    throw new Exception("Stock ID can not be null in request");
                }

                var pagedTransactions = await _transactionService.GetPagedTopTransactionsAsync(request.StockID, request.PageRequest.Page, request.PageRequest.PageSize, request.PageRequest.CancellationToken);

                var responseItems = pagedTransactions.Items
                    .Select(transaction => ConvertModelService.ToDes<Transaction, TransactionInfo>(transaction))
                    .ToList();

                var response = new PagedResult<TransactionInfo>
                {
                    Items = responseItems,
                    TotalCount = pagedTransactions.TotalCount,
                    Page = pagedTransactions.Page,
                    PageSize = pagedTransactions.PageSize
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
        [Route("Store/[action]")]
        public ActionResult<UserPortfolioInfo> AddStore(AddStoreRequest? request)
        {
            try
            {
                var username = User?.Identity?.Name;
                var user = _userRepository.FirstOrDefault(u => u.MobileNumber == username && u.IsVisible == true);
                if (user!.Type != Enums.UserType.Admin)
                {
                    return BadRequest("Access denied");
                }

                var newStore = new Store
                {
                    Name = request?.Name ?? "Store 1",
                    AboutUs = request?.AboutUs,
                    Status = Enums.StoreStatus.Online,
                };

                _storeService.AddStore(newStore);

                var responseModel = ConvertModelService.ToDes<Store, AddStoreResponse>(newStore);

                return Ok(responseModel);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }
    }
}