using DM;
using DM.Models;
using System.ComponentModel.DataAnnotations.Schema;
using static Variables.Enums;

namespace DM.Models 
{
    public class TicketMessage : BaseDM
    {
        [ForeignKey("ReferenceMessageID")]
        public Guid? ReferenceMessageID { get; set; }
        public virtual TicketMessage? ReferenceMessage { get; set; }

        [ForeignKey("TicketID")]
        public Guid? TicketID { get; set; }
        public virtual Ticket? Ticket { get; set; }


        public required string Text { get; set; }

        [ForeignKey("CreatedByID")]
        public Guid? CreatedByID { get; set; }
        public  virtual User? CreatedBy { get; set; }


    }
}

