using System.ComponentModel.DataAnnotations.Schema;
using static Variables.Enums;

namespace BM
{
    public class MoneyTransactionInfo
    {
        public Guid ID { get; set; }
        public MoneyTransactionType Type { get; set; }
        public MoneyTransactionStatus Status { get; set; }
        public required double Amount { get; set; }
        public Guid? UserCardID { get; set; }
        public Guid? FinantialID { get; set; }
        public DateTime DateCreate { get; set; }
    }
}
