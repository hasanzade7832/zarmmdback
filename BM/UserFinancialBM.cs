using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Variables;

namespace BM
{
    public class UserFinancialInfo
    {
        public double TomanBalance { get; set; }

        public double BlockedTomanBalance { get; set; }
    }

    public class UserFinancialRequest
    {
        public required double TomanAmount { get; set; }
        public required Guid CardID { get; set; }
    }

    public class UserFinancialDepositResponse
    {
        public required Guid MoneyTransactionID { get; set; }
        public required string PaymentUrl { get; set; }
    }

    public class UserFinancialDepositCheckResultRequest
    {
        public required Guid MoneyTransactionID { get; set; }
    }

    public class UserFinancialDepositCheckResultResponse
    {
        public required Enums.MoneyTransactionStatus TransactionStatus { get; set; }
    }

    public class AddBalacnceAdmin
    {
        public Guid UserID { get; set; }
        public double AddingBalance { get; set; }
    }
}
