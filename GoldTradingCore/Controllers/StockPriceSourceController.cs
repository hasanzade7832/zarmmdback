using DataAccess;
using Microsoft.AspNetCore.Mvc;
using DM.Models;
using BM;
using Services;
using Variables;
using Microsoft.AspNetCore.Authorization;
using Hubs;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace StockApiGTC.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class StockPriceSourceController : Controller
    {
        private readonly IRepository<User> _userRepository;
        private readonly StockPriceSourceService _stockPriceSourceService;
        private readonly StockService _stockService;
        private readonly HubsService<StoreHub> _hubsService;
        private readonly GroupService _groupService;


        public StockPriceSourceController(
            IRepository<User> userRepository,
            StockPriceSourceService stockPriceUpdateService,
            StockService stockService,
            HubsService<StoreHub> hubsService,
            GroupService groupService
            )
        {
            _userRepository = userRepository;
            _stockPriceSourceService = stockPriceUpdateService;
            _stockService = stockService;
            _hubsService = hubsService;
            _groupService = groupService;
        }

        [Authorize]
        [HttpPost]
        [Route("[action]")]
        public ActionResult<StockPriceSourceResponse> AddOrEditStockPriceSourceByCode(StockPriceSourceAddOrEditRequest request)
        {
            try
            {
                var username = User?.Identity?.Name;
                var user = _userRepository.FirstOrDefault(u => u.MobileNumber == username && u.IsVisible == true);

                if (user!.Type != Enums.UserType.Admin)
                {
                    return BadRequest("Access denied");
                }

                var existedPriceSource = _stockPriceSourceService.GetStockPriceSource(code: request.Code);


                if (existedPriceSource == null)
                {
                    // Add
                    var AddedStockPriceSrouce = _stockPriceSourceService.AddStockPriceSource(new StockPriceSourceAddRequest
                    {
                        SourceUrl = request.SourceUrl ?? throw new InvalidOperationException("SourceUrl is a required property"),
                        Name = request.Name ?? throw new InvalidOperationException("Name is a required property"),
                        Code = request.Code ?? throw new InvalidOperationException("Code is a required property"),
                        Price = request.Price ?? throw new InvalidOperationException("Price is a required property"),
                    });

                    var response = ConvertModelService.ToDes<StockPriceSource, StockPriceSourceResponse>(AddedStockPriceSrouce);

                    return Ok(response);
                }
                else
                {
                    // Edit
                    var EddittedStockPriceSource = _stockPriceSourceService.EditStockPriceSource(new StockPriceSourceEditRequest
                    {
                        ID = existedPriceSource.ID,
                        SourceUrl = request.SourceUrl,
                        Name = request.Name,
                        Code = existedPriceSource.Code,
                        Price = request.Price,
                    });

                    EditConnectedStocksAndBroadcastPricesToAdminsAndClients(request, existedPriceSource, user);

                    var response = ConvertModelService.ToDes<StockPriceSource, StockPriceSourceResponse>(EddittedStockPriceSource);

                    return Ok(response);
                }
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        async private void EditConnectedStocksAndBroadcastPricesToAdminsAndClients(
            StockPriceSourceAddOrEditRequest request,
            StockPriceSource existedPriceSource,
            User user
            )
        {
            var stocksList = _stockService.GetStocksByPriceSource(existedPriceSource.ID);

            foreach (var stock in stocksList)
            {
                try
                {
                    if (stock.Price != request.Price)
                    {
                        var editedStock = _stockService.EditStock(new EditStockRequest
                        {
                            ID = stock.ID,
                            Price = request.Price
                        });

                        await _hubsService.SendToAllAdmins("UpdateStockAdmin", ConvertModelService.ToDes<Stock, StockResponseAdmin>(editedStock));

                        var clientEditedStockResponse = ConvertModelService.ToDes<Stock, StockResponseClient>(editedStock);

                        clientEditedStockResponse.BuyPrice = (double)(stock.Price + (stock.DiffBuyPrice ?? 0));
                        clientEditedStockResponse.SellPrice = (double)(stock.Price - (stock.DiffSellPrice ?? 0));

                        await _hubsService.SendToAll("UpdateStockClient", clientEditedStockResponse);
                    }
                }
                catch (Exception ex)
                {
                    //throw new InvalidOperationException(ex.Message);
                    _ = _hubsService.SendToAllAdmins("ErrorOnStoreHub", $"Error: {ex.Message}");

                    //_ = _hubsService.SendToAllAdmins("ErrorOnStoreHub",
                    //            $"Error: {ex.Message}, " +
                    //            $"{JsonSerializer.Serialize(existedPriceSource, 
                    //            new JsonSerializerOptions { WriteIndented = true, ReferenceHandler = ReferenceHandler.Preserve })}" +
                    //            $"{JsonSerializer.Serialize(request,
                    //            new JsonSerializerOptions { WriteIndented = true, ReferenceHandler = ReferenceHandler.Preserve })}");
                }
            }
        }

        [Authorize]
        [HttpGet]
        [Route("[action]")]
        public ActionResult<List<StockPriceSourceResponse>> GetStockPriceSources()
        {
            try
            {
                var username = User?.Identity?.Name;
                var user = _userRepository.FirstOrDefault(u => u.MobileNumber == username && u.IsVisible == true);

                if (user!.Type != Enums.UserType.Admin)
                {
                    return BadRequest("Access denied");
                }

                var spsList = _stockPriceSourceService.GetStockPriceSources();

                var responseStockPriceSourcesList = new List<StockPriceSourceResponse>();

                if (spsList == null || spsList.Count == 0)
                {
                    return responseStockPriceSourcesList;
                }

                foreach (var sps in spsList)
                {
                    responseStockPriceSourcesList.Add(ConvertModelService.ToDes<StockPriceSource, StockPriceSourceResponse>(sps));
                }

                return Ok(responseStockPriceSourcesList);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);

            }
        }

        [Authorize]
        [HttpPost]
        [Route("[action]")]
        public ActionResult<StockPriceSourceResponse> AddStockPriceSource(StockPriceSourceAddRequest request)
        {
            try
            {
                var username = User?.Identity?.Name;
                var user = _userRepository.FirstOrDefault(u => u.MobileNumber == username && u.IsVisible == true);

                if (user!.Type != Enums.UserType.Admin)
                {
                    return BadRequest("Access denied");
                }

                //var newStockPriceSource = new StockPriceSource
                //{
                //    SourceUrl = request.SourceUrl,
                //    Name = request.Name,
                //    Code = request.Code,
                //    Price = request.Price,
                //};

                var AddedStockPriceSrouce = _stockPriceSourceService.AddStockPriceSource(request);

                var response = ConvertModelService.ToDes<StockPriceSource, StockPriceSourceResponse>(AddedStockPriceSrouce);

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
        public ActionResult<StockPriceSourceResponse> EditStockPriceSource(StockPriceSourceEditRequest request)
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

                var edditedStock = _stockPriceSourceService.EditStockPriceSource(request);

                EditConnectedStocksAndBroadcastPricesToAdminsAndClients(
                    new StockPriceSourceAddOrEditRequest
                    {
                        Code = request.Code,
                        Name = edditedStock.Name,
                        Price = edditedStock.Price,
                        SourceUrl = edditedStock.SourceUrl,
                    },
                    edditedStock,
                    user
                    );

                var response = ConvertModelService.ToDes<StockPriceSource, StockPriceSourceResponse>(edditedStock);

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
        public ActionResult<StockResponse> DeleteStock(StockPriceSourceBaseBM request)
        {
            try
            {
                var username = User?.Identity?.Name;
                var user = _userRepository.FirstOrDefault(u => u.MobileNumber == username && u.IsVisible == true);

                if (user!.Type != Enums.UserType.Admin)
                {
                    BadRequest("Access denied");
                }

                var deletedStock = _stockPriceSourceService.DeleteStockPriceSource(request.ID);

                var response = ConvertModelService.ToDes<StockPriceSource, StockPriceSourceResponse>(deletedStock);

                return Ok(response);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }
    }
}
