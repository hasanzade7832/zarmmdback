using System.ComponentModel.DataAnnotations.Schema;
using static Variables.Enums;

namespace DM.Models
{
    public class MoneyTransaction : BaseDM
    {
        public MoneyTransactionType Type { get; set; }

        public MoneyTransactionStatus Status { get; set; }

        public required double Amount { get; set; }

        [ForeignKey("UserCardID")]
        public Guid? UserCardID { get; set; }
        public virtual UserCard? UserCard { get; set; }

        [ForeignKey("FinantialID")]
        public Guid? FinantialID { get; set; }
        public virtual UserFinancial? UserFinancial { get; set; }
    }
}