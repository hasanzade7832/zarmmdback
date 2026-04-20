using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static Variables.Enums;

namespace BM
{
    public class AddUserCardRequest
    {
        public required string CardNumber { get; set; }
    }

    public class UserCardInfo 
    {
        public Guid ID { get; set; }
        public required Guid UserID { get; set; }
        public string? CardName { get; set; }
        public required string CardNumber { get; set; }
        public string? ShabaNumber { get; set; }
        public CardStatus CardStatus { get; set; }
    }

    public class DeleteUserCardRequest
    {
        public Guid CardID { get; set; }
    }



}
