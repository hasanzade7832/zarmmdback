using DM;
using DM.Models;
using System.ComponentModel.DataAnnotations.Schema;
using static Variables.Enums;


namespace DM.Models
{
    public class Ticket : BaseDM
    {
        public TicketStatus State { get; set; }
        public TicketCategory Category { get; set; }
        public required string Subject { get; set; }

        [ForeignKey("CreatedByID")]
        public Guid? CreatedByID { get; set; }
        public  virtual User? CreatedBy { get; set; }

        [ForeignKey("AnswerByID")]
        public Guid? AnsweredByID { get; set; }
        public virtual User? AnsweredBy { get; set; }


        public DateTime? DateClosed { get; set; }
    }
}