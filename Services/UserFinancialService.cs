using Azure.Core;
using BM;
using DataAccess;
using DM.Models;
using Microsoft.IdentityModel.Tokens;
using Microsoft.VisualBasic;
using System;
using System.Collections.Generic;
using System.IdentityModel.Tokens.Jwt;
using System.Linq;
using System.Net.Http.Headers;
using System.Security.Claims;
using System.Text;
using System.Threading.Tasks;
using Variables;

namespace Services
{
    public class UserFinancialService
    {
        private readonly IRepository<UserFinancial> _userFinancialRepository;
        private readonly IRepository<UserCard> _userCardRepository;
        private readonly IRepository<MoneyTransaction> _moneyTransactionRepository;

        public UserFinancialService(IRepository<UserFinancial> userFinancialRepository, 
            IRepository<UserCard> userCardReposity, 
            IRepository<MoneyTransaction> moneyTransactionRepository)
        {
            _userFinancialRepository = userFinancialRepository;
            _userCardRepository = userCardReposity;
            _moneyTransactionRepository = moneyTransactionRepository;
        }

        public UserFinancial InitializeUserFinancial(Guid userID)
        {
            var newUserFinancial = new UserFinancial
            {
                TomanBalance = 0,
                BlockedTomanBalance = 0,
                UserID = userID
            };

            _userFinancialRepository.Insert(newUserFinancial);

            return newUserFinancial;
        }
        public UserFinancial GetUserFinancial(Guid userID)
        {
            UserFinancial financial = _userFinancialRepository.FirstOrDefault(u => u.UserID == userID && u.IsVisible == true)
                ?? InitializeUserFinancial(userID);
           
            return financial;
        }

        public UserFinancialDepositResponse GenerateDepositUrl(Guid userID, Guid cardID, double depositTomanAmount)
        {
            var financian = _userFinancialRepository.FirstOrDefault(u => u.UserID == userID && u.IsVisible == true)
                ?? InitializeUserFinancial(userID);

            var userCard = _userCardRepository.FirstOrDefault(u => u.ID == cardID && u.IsVisible == true);
            if (financian == null)
            {
                throw new InvalidOperationException("User card information not found");
            }

            // Some extra bank operations
            var PaymentUrl = "";

            var newMoneyTransaction = new MoneyTransaction
            {
                Type = Enums.MoneyTransactionType.Deposit,
                Status = Enums.MoneyTransactionStatus.Started,
                Amount = depositTomanAmount,
                UserCardID = userCard.ID,
                FinantialID = financian.ID,
            };

            _moneyTransactionRepository.Insert(newMoneyTransaction);


            return new UserFinancialDepositResponse { 
                MoneyTransactionID = newMoneyTransaction.ID,
                PaymentUrl = PaymentUrl,
            };
        }

        public void CompleteDeposit(Guid moneyTransactionID, double depositTomanAmount)
        {
            var moneyTransaction = _moneyTransactionRepository.FirstOrDefault(m => m.ID == moneyTransactionID
                && m.IsVisible == true);

            // Some extra bank operations
            // Some extra bank operations
            // Some extra bank operations

            if (true)
            {
                // SUCCESS
                moneyTransaction.Status = Enums.MoneyTransactionStatus.Done;
                moneyTransaction.DateUpdate = DateTime.UtcNow;

                var financial = _userFinancialRepository.FirstOrDefault(uf => uf.ID == moneyTransaction.UserFinancial.ID
                    && uf.IsVisible == true);
                financial.TomanBalance += moneyTransaction.Amount;
                financial.DateUpdate = DateTime.UtcNow;

                _userFinancialRepository.Update(financial);
                _moneyTransactionRepository.Update(moneyTransaction);
            }
            else
            {
                // FAIL
                // SUCCESS
                moneyTransaction.Status = Enums.MoneyTransactionStatus.Failed; // OR Canceled

                _moneyTransactionRepository.Update(moneyTransaction);
            }
        }

        public Enums.MoneyTransactionStatus CheckDepositResult(Guid moneyTransactionID)
        {
            var moneyTransaction = _moneyTransactionRepository.FirstOrDefault(m => m.ID == moneyTransactionID && m.IsVisible == true);
            if (moneyTransaction == null) 
            {
                throw new InvalidOperationException("Money transaction not found");
            }

            return moneyTransaction.Status;
        }

        public Enums.MoneyTransactionStatus Withdraw(Guid userID, Guid CardID, double withdrawTomanAmount)
        {
            var financial = _userFinancialRepository.FirstOrDefault(u => u.UserID == userID && u.IsVisible == true) 
                ?? InitializeUserFinancial(userID);

            var userCard = _userCardRepository.FirstOrDefault(u => u.UserID == userID && u.IsVisible == true) 
                ?? throw new InvalidOperationException("User card not Existed");

            if (financial.TomanBalance - withdrawTomanAmount < 0)
            {
                throw new InvalidOperationException("WithDraw transaction failed due to insufficient balance");
            }

            var newMoneyTransaction = new MoneyTransaction
            {
                Type = Enums.MoneyTransactionType.Withdraw,
                Status = Enums.MoneyTransactionStatus.Started,
                Amount = withdrawTomanAmount,
                UserCardID = userCard.ID,
                FinantialID = financial.ID,
            };

            _moneyTransactionRepository.Insert(newMoneyTransaction);

            // Some extra bank operations

            if (true) 
            {
                // SUCCESS
                financial.TomanBalance -= newMoneyTransaction.Amount;
                newMoneyTransaction.Status = Enums.MoneyTransactionStatus.Done;
            }
            else 
            {
                // FAIL
                newMoneyTransaction.Status = Enums.MoneyTransactionStatus.Failed; // OR Canceled
            }

            financial.DateUpdate = DateTime.Now;

            _userFinancialRepository.Update(financial);
            _moneyTransactionRepository.Update(newMoneyTransaction);

            return newMoneyTransaction.Status;
        }

        public UserFinancial AddTomanBalance(Guid userID, double addingBalance)
        {

            UserFinancial userFinancial = GetUserFinancial(userID)
                ?? InitializeUserFinancial(userID);

            userFinancial.TomanBalance += addingBalance;

            _userFinancialRepository.Update(userFinancial);

            return userFinancial;
        }

        public void AddBlockedTomansBalance(Order order, UserFinancial userFinantial)
        {
            userFinantial.TomanBalance -= order.Value; //??
            userFinantial.BlockedTomanBalance += order.Value;


            _userFinancialRepository.Update(userFinantial);
        }
    }
}
