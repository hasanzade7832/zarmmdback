using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static Variables.Enums;

namespace BM
{
    public class CreateTicketRequest
    {
        public TicketCategory Category { get; set; }
        public required string Subject { get; set; }
    }

    public class TicketInfo
    {
        public Guid ID { get; set; }
        public TicketStatus State { get; set; }
        public TicketCategory Category { get; set; }
        public string Subject { get; set; }
        public Guid? CreatedByID { get; set; }
        public DateTime? DateClosed { get; set; }
        public Guid? AnswerByID { get; set; }
    }
    public class SetTicektAdminRequest
    {
        public Guid TicketID { get; set; }
    }

    public class CloseTicektRequest
    {
        public Guid TicketID { get; set; }
    }
}
