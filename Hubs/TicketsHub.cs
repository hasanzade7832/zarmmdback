using Microsoft.AspNetCore.SignalR;
using Services;
using DataAccess;
using DM.Models;
using BM;
using Variables;
using Microsoft.IdentityModel.Tokens;

namespace Hubs
{
    // [Authorize]
    public class TicketsHub : Hub
    {
        private static readonly Dictionary<int, string> MasterIdToConnectionId = [];
        private readonly IRepository<User> _userRepository;
        private readonly UserFinancialService _userFinancialService;
        private readonly UserPortfolioService _userPortfolioService;
        private readonly OrderService _orderService;
        private readonly TransactionService _transactionService;
        private readonly JwtService _jwtService;
        private readonly HubConnectionMapperService _hubConnectionMappingService;
        private readonly TicketMessageService _ticketMessageService;
        private readonly TicketService _ticketService;
        private readonly HubsService<TicketsHub> _ticketsHubService;




        public TicketsHub(IRepository<User> userRepository,
            UserFinancialService userFinancialService,
            UserPortfolioService userPortfolioService,
            OrderService orderService, TransactionService transactionService, 
            JwtService jwtService,
            HubConnectionMapperService hubConnectionMappingService,
            TicketMessageService ticketMessageService,
            TicketService ticketService,
            HubsService<TicketsHub> ticketsHubService
            )
        {
            _userRepository = userRepository;
            _userFinancialService = userFinancialService;
            _userPortfolioService = userPortfolioService;
            _orderService = orderService;
            _transactionService = transactionService;
            _jwtService = jwtService;
            _hubConnectionMappingService = hubConnectionMappingService;
            _ticketMessageService = ticketMessageService;
            _ticketService = ticketService;
            _ticketsHubService = ticketsHubService;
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

                await Clients.Caller.SendAsync("InitializeConnection");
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


        public async Task SendTicektMessage(string token, SendTicketMessageRequest request)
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

                var ticekMessagesList = _ticketMessageService.GetTicketMessagesList(request.TicketID);

                var ticket = _ticketService.GetTicket(request.TicketID);

                if (ticket == null)
                {
                    await Clients.Caller.SendAsync("TicketNotFound, Ticket not found");
                }

                if (ticket.State == Enums.TicketStatus.Closed)
                {
                    await Clients.Caller.SendAsync("TicektIsAlreadyClosed, Ticekt is already closed");
                }

                var newTicekMessage = _ticketMessageService.SendTicektMessage(request, user.ID);

                if (ticekMessagesList.IsNullOrEmpty())
                {
                    // if ticek Messages List Is Null Or Empty, it's first message. broadcast to all admins
                    _ = _ticketsHubService.SendToAllAdmins("AddNewTicekt", ConvertModelService.ToDes<TicketMessage, TicketMessageInfo>(newTicekMessage));
                }
                else
                {

                    Guid? sendingUserBroadcast;

                    if (newTicekMessage.CreatedByID == user.ID && user.Type == Enums.UserType.Admin)
                    {
                        sendingUserBroadcast = user.ID; //AdminID 



                        if (ticket.AnsweredByID == null)
                        {
                            _ticketService.SetTicektAdmin(ticket.ID, (Guid)sendingUserBroadcast); //set Ticket Admin
                        }
                    }
                    else
                    {
                        sendingUserBroadcast = user.ID;
                    }
                    _ = _ticketsHubService.SendToUser((Guid)sendingUserBroadcast, "AddNewTicekt", ConvertModelService.ToDes<TicketMessage, TicketMessageInfo>(newTicekMessage));
                    //_ = _ticketsHubService.SendToUser((Guid)ticket.CreatedByID!, "AddedNewTicekt", ConvertModelService.ToDes<TicketMessage, TicketMessageInfo>(newTicekMessage));
                    //_ = _ticketsHubService.SendToUser((Guid)ticket.AnsweredByID!, "AddedNewTicekt", ConvertModelService.ToDes<TicketMessage, TicketMessageInfo>(newTicekMessage));
                }
                var responseObject = ConvertModelService.ToDes<TicketMessage, TicketMessageInfo>(newTicekMessage);

                await Clients.Caller.SendAsync("AddNewTicekt", responseObject);

            }
            catch (Exception ex)
            {
                await Clients.Caller.SendAsync("AddNewTicekt", "Error:", ex.Message);
            }
        }
    }
}