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
using Microsoft.IdentityModel.Tokens;
using Hubs;


namespace StockApiGTC.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class TicketMessageController : Controller
    {
        private readonly IRepository<User> _userRepository;
        private readonly TicketService _ticketService;
        private readonly TicketMessageService _ticketMessageService;

        private readonly HubsService<TicketsHub> _ticketsHubService;


        public TicketMessageController(IRepository<User> userRepository, TicketService ticketService, 
            TicketMessageService ticketMessageService, HubsService<TicketsHub> ticketsHubService)
        {
            _userRepository = userRepository;
            _ticketService = ticketService;
            _ticketMessageService = ticketMessageService;
            _ticketsHubService = ticketsHubService;
        }


        [Authorize]
        [HttpPost]
        [Route("[action]")]
        public ActionResult<TicketMessageInfo> SendTicektMessage(SendTicketMessageRequest request)
        {
            try
            {
                var username = User?.Identity?.Name;
                var user = _userRepository.FirstOrDefault(u => u.MobileNumber == username && u.IsVisible == true)!;

                var ticekMessagesList = _ticketMessageService.GetTicketMessagesList(request.TicketID);

                var ticket = _ticketService.GetTicket(request.TicketID);

                if (ticket == null)
                {
                    return BadRequest("Ticket not found");
                }

                if (ticket.State == Enums.TicketStatus.Closed)
                {
                    return BadRequest("Ticekt is already closed");
                }

                var newTicekMessage = _ticketMessageService.SendTicektMessage(request, user.ID);

                if (ticekMessagesList.IsNullOrEmpty())
                {
                    // if ticek Messages List Is Null Or Empty, it's first message. broadcast to all admins
                    _ = _ticketsHubService.SendToAllAdmins("AddedNewTicekt", 
                        ConvertModelService.ToDes<TicketMessage, TicketMessageInfo>(newTicekMessage));
                }
                else
                {
                    
                    Guid? sendingUserBroadcast;

                    if (ticket.CreatedByID == user.ID)
                    {
                        sendingUserBroadcast = ticket.AnsweredByID; //AdminID 



                        //if (ticket.AnsweredByID == null)
                        //{
                        //    _ticketService.SetTicektAdmin(ticket.ID, (Guid)sendingUserBroadcast); //set Ticket Admin
                        //}
                    }
                    else
                    {
                        sendingUserBroadcast = ticket.CreatedByID;
                    }

                    _ = _ticketsHubService.SendToUser((Guid)sendingUserBroadcast, "AddedNewMessage", 
                        ConvertModelService.ToDes<TicketMessage, TicketMessageInfo>(newTicekMessage));
                }


                var responseObject = ConvertModelService.ToDes<TicketMessage, TicketMessageInfo>(newTicekMessage);


                return Ok(responseObject);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }



    }
}