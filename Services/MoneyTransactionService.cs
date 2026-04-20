using BM;
using DataAccess;
using DM;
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
using static Variables.Enums;


namespace Services
{
    public class MoneyTransactionService
    {
        private readonly IRepository<User> _userRepository;
        private readonly IRepository<MoneyTransaction> _moneyTransactionRepository;
        private readonly IRepository<UserCard> _userCardRepository;

        public MoneyTransactionService(IRepository<User> userRepository, 
            IRepository<MoneyTransaction> moneyTransactionRepository,
            IRepository<UserCard> userCardRepository)
        {
            _userRepository = userRepository;
            _moneyTransactionRepository = moneyTransactionRepository;
            _userCardRepository = userCardRepository;
        }


        public List<MoneyTransaction> UserMoneyTransactions(Guid userID)
        {
            var moneyTransactionsList = _moneyTransactionRepository.Where(mt => mt.UserCard!.UserID == userID && mt.IsVisible == true);

            return [.. moneyTransactionsList];
        }

        public MoneyTransaction AddMoneyTransaction(Guid financialID, Guid cardID, double amount, MoneyTransactionType transactionType)
        {
            if (amount < 0)
            {
                throw new InvalidOperationException("Amount must be more than 0");
            }

            var userCard = _userCardRepository.FirstOrDefault(uc => uc.ID == cardID && uc.IsVisible == true) 
                ?? throw new InvalidOperationException("User card not fount");

            var newMoneyTransaction = new MoneyTransaction
            {
                Type = transactionType,
                Status = MoneyTransactionStatus.Started,
                Amount = amount,
                UserCardID = cardID,
                FinantialID = financialID
            };

            _moneyTransactionRepository.Insert(newMoneyTransaction);

            return newMoneyTransaction;
        }

    }
}
