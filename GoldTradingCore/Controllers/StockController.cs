using DataAccess;
using Microsoft.AspNetCore.Mvc;
using DM.Models;
using BM;
using Services;
using Variables;
using Microsoft.AspNetCore.Authorization;
using Hubs;


namespace StockApiGTC.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class StockController : Controller
    {
        private readonly IRepository<User> _userRepository;
        private readonly StockService _stockService;

        public StockController(IRepository<User> userRepository, StockService stockService)
        {
            _userRepository = userRepository;
            _stockService = stockService;
        }


        [Authorize]
        [HttpGet]
        [Route("[action]")]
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
                    var responseModel = ConvertModelService.ToDes<Stock, StockResponse>(stock);

                    responseStocksList.Add(responseModel);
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
        [Route("[action]")]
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
                    PriceSourceID = request.PriceSourceID,
                };

                _stockService.AddStock(newStock);

                var responseModel = ConvertModelService.ToDes<Stock, StockResponse>(newStock);
              
                return Ok(responseModel);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [Authorize]
        [HttpPost]
        [Route("[action]")]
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

                if (request.ID == null)
                {
                    return BadRequest("ID can not be empty");
                }

                var EddittedStock = _stockService.EditStock(request);


                var responseModel = ConvertModelService.ToDes<Stock, StockResponse>(EddittedStock);

                return Ok(responseModel);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [Authorize]
        [HttpPost]
        [Route("[action]")]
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

                var responseModel = ConvertModelService.ToDes<Stock, StockResponse>(deletedStock);

                return Ok(responseModel);

            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }
    }
}
