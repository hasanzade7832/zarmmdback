using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using static Variables.Enums;

namespace DM.Models
{
    public class UserCard : BaseDM
    {
        [ForeignKey("UserID")]
        public Guid? UserID { get; set; }
        public  virtual User? User { get; set; }

        public string? CardName { get; set; }
        public required string CardNumber { get; set; }
        public string? ShabaNumber { get; set; }
        public CardStatus CardStatus { get; set; }
    }
}
