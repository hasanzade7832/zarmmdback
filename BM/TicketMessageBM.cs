using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static Variables.Enums;

namespace BM
{
    public class SendTicketMessageRequest
    {
        public Guid TicketID { get; set; }
        public Guid? ReferenceMessageID { get; set; }
        public required string Text { get; set; }
    }

    public class TicketMessageInfo
    {
        public Guid ID { get; set; }

        public Guid? ReferenceMessageID { get; set; }

        public Guid? TicketID { get; set; }

        public string Text { get; set; }
        public Guid? CreatedByID { get; set; }
    }
}
