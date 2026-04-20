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
using static Variables.Enums;

namespace Services
{
    public class TicketService
    {
        private readonly IRepository<Ticket> _ticketRepository;

        public TicketService(IRepository<Ticket> ticketRepository)
        {
            _ticketRepository = ticketRepository;
        }



        public Ticket CreateTicket(CreateTicketRequest addingTicket, Guid userID)
        {

            if (!Enum.IsDefined(typeof(TicketCategory), addingTicket.Category))
            {
                throw new ArgumentException("Enter a valid category");
            }


            var newTicket = new Ticket
            {
                State = TicketStatus.Open,
                Category = addingTicket.Category,
                Subject = addingTicket.Subject,
                CreatedByID = userID,
            };

            _ticketRepository.Insert(newTicket);


            return newTicket;
        }


        public List<Ticket> GetUserTicketsList(Guid userID)
        {
            var userTicketsList = _ticketRepository.Where(ticket => ticket.IsVisible == true && ticket.CreatedByID == userID);
           
            return [.. userTicketsList];

        }


        public Ticket GetTicket(Guid ticektID)
        {
            var ticket = _ticketRepository.FirstOrDefault(ticket => ticket.IsVisible == true && ticket.ID == ticektID)!;

            return ticket;

        }
        public Ticket SetTicektAdmin(Guid ticektID, Guid answerByID)
        {
            var existedTicekt = _ticketRepository.FirstOrDefault(ticket => ticket.ID == ticektID && ticket.IsVisible == true)
                ?? throw new InvalidOperationException("Ticket not found");

            existedTicekt.AnsweredByID = answerByID;

            _ticketRepository.Update(existedTicekt);

            return existedTicekt;
        }

        public Ticket CloseTicekt(Guid ticektID)
        {
            var existedTicekt = _ticketRepository.FirstOrDefault(ticket => ticket.ID == ticektID && ticket.IsVisible == true)
                ?? throw new InvalidOperationException("Ticket not found");

            if (existedTicekt.State == Enums.TicketStatus.Closed)
            {
                throw new InvalidOperationException("Ticekt is already closed");

            }


            existedTicekt.State = TicketStatus.Closed;
            existedTicekt.DateClosed = DateTime.Now;

            _ticketRepository.Update(existedTicekt);

            return existedTicekt;
        }





    }
}
