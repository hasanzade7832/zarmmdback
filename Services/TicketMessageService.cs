using BM;
using DataAccess;
using DM;
using DM.Models;
using Microsoft.IdentityModel.Tokens;
using Microsoft.VisualBasic;
using System;
using System.Collections.Generic;
using System.IdentityModel.Tokens.Jwt;
using System.Linq;
using System.Net.Http.Headers;
using System.Security.Claims;
using System.Text;
using System.Threading.Tasks;
using Variables;
using static System.Net.Mime.MediaTypeNames;
using static Variables.Enums;

namespace Services
{
    public class TicketMessageService
    {
        private readonly IRepository<Ticket> _ticketRepository;
        private readonly IRepository<TicketMessage> _ticketMessageRepository;


        public TicketMessageService(IRepository<Ticket> ticketRepository, IRepository<TicketMessage> ticketMessageRepository)
        {
            _ticketRepository = ticketRepository;
            _ticketMessageRepository = ticketMessageRepository;
        }

        public TicketMessage SendTicektMessage(SendTicketMessageRequest addingTicketMessage, Guid userID)
        {

            var ticekt = _ticketRepository.FirstOrDefault(ticekt => ticekt.ID == addingTicketMessage.TicketID && ticekt.IsVisible == true);
            if (ticekt == null) 
            { 
                throw new ArgumentException("Enter a valid ticektID");
            }


            var newTicketMessage = new TicketMessage
            {
                ReferenceMessageID = addingTicketMessage.ReferenceMessageID,
                TicketID = ticekt.ID,
                Text = addingTicketMessage.Text,
                CreatedByID = userID
            };

            _ticketMessageRepository.Insert(newTicketMessage);


            return newTicketMessage;
        }

        public List<TicketMessage> GetTicketMessagesList(Guid TicektID)
        {

            var ticekt = _ticketRepository.FirstOrDefault(ticekt => ticekt.ID == TicektID && ticekt.IsVisible == true);
            if (ticekt == null)
            {
                throw new ArgumentException("Enter a valid ticektID");
            }

            var ticketMessagesList = _ticketMessageRepository.Where(ticketMessage => ticketMessage.IsVisible == true && ticketMessage.TicketID == ticekt.ID);

            return [.. ticketMessagesList];

        }


    }
}
