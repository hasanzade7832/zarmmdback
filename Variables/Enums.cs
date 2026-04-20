using System.ComponentModel;
using System.ComponentModel.DataAnnotations;

namespace Variables
{
    public class Enums
    {
        public enum UserStatus
        {
            [Display(Name = "Inactive User")]
            Inactive = 0,
            Basic = 1,
            Intermediate = 2,
            Advanced = 3
        }

        public enum UserLevel
        {
            One = 0,
            Two = 1,
            Bronze = 2,
            Silver = 3,
            Gold = 4
        }

        public enum CardStatus
        {
            NotVerified = 0,
            Pending = 1,
            Verified = 2
        }

        public enum OrderSide
        {
            Buy = 0,
            Sell = 1
        }

        public enum OrderStatus
        {
            Added = 0, // Open
            Closed = 1, // Trading: Off
            CreatedEdit = 2, // Added order after edit is open
            ClosedEdit = 3, // Closed order
            Canceled = 4,
            Executed = 5, // Done Completely
            SemiExecuted = 6, // Open
            Rejected = 7 // Rejected in easy trade
        }

        public enum MoneyTransactionType
        {
            Deposit = 0,
            Withdraw = 1
        }

        public enum MoneyTransactionStatus
        {
            Started = 0,
            Canceled = 1,
            Failed = 2,
            Done = 3
        }

        public enum UserType
        {
            Guest = 0,
            Regular = 1,
            Admin = 2
        }

        public enum TicketStatus
        {
            Open = 0,
            //InProgress = 2,
            Closed = 1
        }

        public enum TicketCategory
        {
            Accounting = 0,
            Authentication = 1,
            Support = 2,
            Management = 3,
        }

        public enum StockStatus //checking in service
        {
            Deactive = 0,
            OnlyBuy = 1,
            OnlySell = 2,
            BuyAndSell = 3,
        }

        public enum AutoMode
        {
            Normal = 0,
            AutoAccept = 1,
            AutoReject = 2,
        }

        public enum StockTradingMode
        {
            Weight = 0,
            Count = 1,
        }

        public enum StoreStatus //checking in controller
        {
            Offline = 0,
            Online = 1,
            Deactive = 2,
        }
    }
}