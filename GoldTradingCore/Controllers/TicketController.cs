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
    public class TicketController : Controller
    {
        private readonly IRepository<User> _userRepository;
        private readonly TicketService _ticketService;

        private readonly HubsService<TicketsHub> _ticketsHubService;

        public TicketController(IRepository<User> userRepository, TicketService ticketService, 
            HubsService<TicketsHub> ticketsHubService)
        {
            _userRepository = userRepository;
            _ticketService = ticketService;
            _ticketsHubService = ticketsHubService;
        }


        [Authorize]
        [HttpPost]
        [Route("[action]")]
        public ActionResult<TicketInfo> CreateTicket(CreateTicketRequest request)
        {
            try
            {
                var username = User?.Identity?.Name;
                var user = _userRepository.FirstOrDefault(u => u.MobileNumber == username && u.IsVisible == true)!;

                var newTicekt = _ticketService.CreateTicket(request, user.ID);

                var responseObject = ConvertModelService.ToDes<Ticket, TicketInfo>(newTicekt);


                return Ok(responseObject);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [Authorize]
        [HttpPost]
        [Route("[action]")]
        public ActionResult<TicketInfo> CloseTicket(CloseTicektRequest request)
        {
            try
            {
                var username = User?.Identity?.Name;
                var user = _userRepository.FirstOrDefault(u => u.MobileNumber == username && u.IsVisible == true)!;
                if (user!.Type != Enums.UserType.Admin)
                {
                    return BadRequest("Access denied");
                }

                var closingTicekt = _ticketService.CloseTicekt(request.TicketID);

                var responseObject = ConvertModelService.ToDes<Ticket, TicketInfo>(closingTicekt);

                _ = _ticketsHubService.SendToUser((Guid)closingTicekt.CreatedByID, "CloseTicekt", responseObject);

                return Ok(responseObject);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }
    }
}