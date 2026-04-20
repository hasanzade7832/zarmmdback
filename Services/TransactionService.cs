using BM;
using DataAccess;
using DM;
using DM.Models;
using Microsoft.Data.SqlClient;
using Microsoft.IdentityModel.Tokens;
using Microsoft.VisualBasic;
using System;
using System.Collections.Generic;
using System.Data;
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
    public class TransactionService
    {
        private readonly IRepository<Transaction> _transactionRepository;
        private readonly IRepository<Order> _orderRepository;
        private readonly IRepository<UserFinancial> _userFinancialRepository;
        private readonly IRepository<UserPortfolio> _userPortfolioRepository;
        private readonly IRepository<Stock> _stockRepository;


        private readonly UserFinancialService _userFinancialService;
        private readonly UserPortfolioService _userPortfolioService;

        private readonly GTCDbContext _gtcDbContext;


        public TransactionService(IRepository<Transaction> transactionRepository, IRepository<Order> orderRepository,
            IRepository<UserFinancial> userFinancialRepository,
            IRepository<UserPortfolio> userPortfolioRepository,
            IRepository<Stock> stockRepository,
            UserFinancialService userFinancialService,
            UserPortfolioService userPortfolioService
            
            )
        {
            _transactionRepository = transactionRepository;
            _orderRepository = orderRepository;
            _userFinancialRepository = userFinancialRepository;
            _userPortfolioRepository = userPortfolioRepository;
            _userFinancialService = userFinancialService;
            _userPortfolioService = userPortfolioService;
            _stockRepository = stockRepository;
        }

        //public List<Transaction> GetAllTransactions()
        //{
        //    return
        //        [
        //            .. _transactionRepository.Where(transaction => transaction.IsVisible == true)
        //                            .OrderByDescending(transaction => transaction.DateCreate),
        //        ];
        //}

        //public List<Transaction> GetAllTransactions(Guid? stockID)
        //{
        //    return [
        //            .. _transactionRepository.Where(transaction => transaction.SellOrder!.StockID == stockID
        //                            && transaction.IsVisible == true)
        //                            .OrderByDescending(transaction => transaction.DateCreate),
        //    ];
        //}

        public List<Transaction> GetTopNTransactions(Guid stockID, int numberOfTransactions)
        {
            var top10Transactions = _transactionRepository.Where(transaction =>
            (transaction.SellOrder!.StockID == stockID
                && transaction.IsVisible == true) ||
            (transaction.BuyOrder!.StockID == stockID
                && transaction.IsVisible == true))
                .OrderByDescending(transaction => transaction.DateCreate)
                .Take(numberOfTransactions)
                .ToList();

            return top10Transactions;
        }

        public async Task<PagedResult<Transaction>> GetPagedTopTransactionsAsync(Guid stockID, int page, int pageSize, CancellationToken cancellationToken)
        {
            var query = _transactionRepository
                .Query()
                .Where(transaction =>
                    (transaction.SellOrder!.StockID == stockID && transaction.IsVisible == true) ||
                    (transaction.BuyOrder!.StockID == stockID && transaction.IsVisible == true))
                .OrderByDescending(transaction => transaction.DateCreate);

            return await query.ToPagedResultAsync(page, pageSize, cancellationToken);
        }

        public List<Transaction> UserTransactions(Guid userID)
        {
            var userCardsList = _transactionRepository.Where(transaction =>
            (transaction.BuyOrder!.UserID == userID || transaction.SellOrder!.UserID == userID)
            && transaction.IsVisible == true);

            return [.. userCardsList];
        }

        public List<Transaction> UserTransactions(Guid userID, Guid stockID)
        {
            var userCardsList = _transactionRepository.Where(transaction =>
            (transaction.BuyOrder!.UserID == userID
            || transaction.SellOrder!.UserID == userID)
            && transaction.BuyOrder.StockID == stockID
            && transaction.IsVisible == true);

            return [.. userCardsList];
        }

        public Transaction AddTransaction(Guid buyOrderID, Guid sellOrderID)
        {
            var buyOrder = _orderRepository.FirstOrDefault(order => order.ID == buyOrderID
            && order.OrderSide == OrderSide.Buy
            && order.IsActive == true &&
            order.IsVisible == true
            )!;

            var sellOrder = _orderRepository.FirstOrDefault(order => order.ID == sellOrderID && order.OrderSide == OrderSide.Sell
            && order.IsActive == true &&
            order.IsVisible == true)!;

            Transaction response;

            try
            {
                if (sellOrder.NotExecutedVolume > buyOrder.NotExecutedVolume)
                {
                    response = FullySemiCalculationAndExecution(buyOrder, sellOrder);
                }
                else if (sellOrder.NotExecutedVolume < buyOrder.NotExecutedVolume)
                {
                    response = FullySemiCalculationAndExecution(sellOrder, buyOrder);
                }
                else //(sellOrder.Volume == buyOrder.Volume)
                {
                    response = FullyFullyCalculationAndExecution(buyOrder, sellOrder);
                }
            }
            catch { throw; }

            return response;
        }

        public Transaction FullySemiCalculationAndExecution(Order fullyExecutedOrder, Order semiExecutedOrder)
        {
            Order sellOrder;
            Order buyOrder;

            if (fullyExecutedOrder.OrderSide == OrderSide.Sell)
            {
                sellOrder = fullyExecutedOrder;
                buyOrder = semiExecutedOrder;
            }
            else
            {
                sellOrder = semiExecutedOrder;
                buyOrder = fullyExecutedOrder;
            }


            semiExecutedOrder.OrderStatus = Enums.OrderStatus.SemiExecuted;
            semiExecutedOrder.NotExecutedVolume -= fullyExecutedOrder.NotExecutedVolume;
            semiExecutedOrder.DateUpdate = DateTime.Now;

            fullyExecutedOrder.OrderStatus = Enums.OrderStatus.Executed;
            fullyExecutedOrder.NotExecutedVolume = 0;
            fullyExecutedOrder.IsActive = false;
            fullyExecutedOrder.DateUpdate = DateTime.Now;

            //if (orderStock!.CommissionGoldBase != null)
            //    semiExecutedOrder.CommissionToman = (semiExecutedOrder.Volume * orderStock.CommissionGoldBase) * semiExecutedOr

            try
            {
                return MakeTransactionAndExecuteOrders(sellOrder, buyOrder, semiExecutedOrder, fullyExecutedOrder);
            }
            catch { throw; }
        }

        public Transaction FullyFullyCalculationAndExecution(Order fullyExecutedOrder1, Order fullyExecutedOrder2)
        {
            Order sellOrder;
            Order buyOrder;

            if (fullyExecutedOrder1.OrderSide == OrderSide.Sell)
            {
                sellOrder = fullyExecutedOrder1;
                buyOrder = fullyExecutedOrder2;
            }
            else
            {
                sellOrder = fullyExecutedOrder2;
                buyOrder = fullyExecutedOrder1;
            }

            fullyExecutedOrder2.OrderStatus = Enums.OrderStatus.Executed;
            fullyExecutedOrder2.NotExecutedVolume = 0;
            fullyExecutedOrder2.IsActive = false;
            fullyExecutedOrder2.DateUpdate = DateTime.Now;

            fullyExecutedOrder1.OrderStatus = Enums.OrderStatus.Executed;
            fullyExecutedOrder1.NotExecutedVolume = 0;
            fullyExecutedOrder1.IsActive = false;
            fullyExecutedOrder1.DateUpdate = DateTime.Now;

            //if (orderStock!.CommissionGoldBase != null)
            //    semiExecutedOrder.CommissionToman = (semiExecutedOrder.Volume * orderStock.CommissionGoldBase) * semiExecutedOr

            try
            {
                return MakeTransactionAndExecuteOrders(sellOrder, buyOrder, fullyExecutedOrder2, fullyExecutedOrder1);
            }
            catch { throw; }
        }

        public Transaction MakeTransactionAndExecuteOrders(Order sellOrder, Order buyOrder, Order semiExecutedOrder,
            Order fullyExecutedOrder)
        {
            var sellerFinancial = _userFinancialService.GetUserFinancial(sellOrder.UserID ?? Guid.Empty);
            var buyerFinancial = _userFinancialService.GetUserFinancial(buyOrder.UserID ?? Guid.Empty);

            var sellerPortfolio = _userPortfolioService.GetUserPortfolio(sellOrder.UserID ?? Guid.Empty, sellOrder.Stock!.ID, true)!;
            var BuyerPortfolio = _userPortfolioService.GetUserPortfolio(buyOrder.UserID ?? Guid.Empty, buyOrder.Stock!.ID, true)!;

            var valueOfTheTransaction = fullyExecutedOrder.Volume * fullyExecutedOrder.Price;

            sellerPortfolio.BlockedVolume -= fullyExecutedOrder.Volume;
            sellerPortfolio.Volume -= fullyExecutedOrder.Volume;
            BuyerPortfolio.Volume += fullyExecutedOrder.Volume;

            buyerFinancial.BlockedTomanBalance -= valueOfTheTransaction;
            sellerFinancial.TomanBalance += valueOfTheTransaction;

            var newTransaction = new Transaction
            {
                SellOrder = sellOrder,
                BuyOrder = buyOrder,
                Price = buyOrder.Price,
                Volume = fullyExecutedOrder.Volume,
                Value = fullyExecutedOrder.Volume * fullyExecutedOrder.Price,
                TotalCommission = fullyExecutedOrder.CommissionToman + semiExecutedOrder.CommissionToman,
            };

            try
            {
                ExecuteTransactionSP(semiExecutedOrder, fullyExecutedOrder, newTransaction,
                sellerFinancial, buyerFinancial,
                sellerPortfolio, BuyerPortfolio
                );
            }
            catch { throw; }

            return newTransaction;
        }


        public Transaction Make_ET_TransactionAndExecuteOrders(Order requestOrder)
        {

            var order = _orderRepository.FirstOrDefault(order => order.ID == requestOrder.ID && order.IsVisible == true);
            var stock = _stockRepository.FirstOrDefault(stock => stock.ID == order.StockID);

            UserFinancial buyerFinancial = new UserFinancial();
            UserPortfolio buyerPortfolio = new UserPortfolio();

            var valueOfTheTransaction = order.Volume * order.Price;

            if (order.OrderSide == OrderSide.Buy)
            {
                buyerFinancial = _userFinancialService.GetUserFinancial(order.UserID ?? Guid.Empty);
                buyerFinancial.BlockedTomanBalance -= valueOfTheTransaction;

                buyerPortfolio = _userPortfolioService.GetUserPortfolio(order.UserID ?? Guid.Empty, order.Stock!.ID, true)!;
                buyerPortfolio.Volume += order.Volume;

                stock.Balance -= order.Volume;
            }

            if (order.OrderSide == OrderSide.Sell)
            {
                buyerFinancial = _userFinancialService.GetUserFinancial(order.UserID ?? Guid.Empty);
                buyerFinancial.TomanBalance += order.Price * order.Volume;

                buyerPortfolio = _userPortfolioService.GetUserPortfolio(order.UserID ?? Guid.Empty, order.Stock!.ID, true)!;
                buyerPortfolio.BlockedVolume -= order.Volume;

                stock.Balance += order.Volume;
            }



            var newTransaction = new Transaction
            {
                SellOrder = (order.OrderSide == OrderSide.Sell) ? order : null,
                BuyOrder = (order.OrderSide == OrderSide.Buy) ? order : null,
                Price = order.Price,
                Volume = order.Volume,
                Value = order.Volume * order.Price,
                TotalCommission = order.CommissionToman
            };

            try
            {
                ExecuteET_TransactionSP(stock, order, newTransaction, buyerFinancial, buyerPortfolio);
            }

            catch { throw; }

            return newTransaction;
        }


        private void ExecuteTransactionSP(Order semiExecutedOrder, Order fullyExecutedOrder, Transaction newTransaction,
            UserFinancial sellerFinancial, UserFinancial buyerFinancial,
            UserPortfolio sellerPortfolio, UserPortfolio buyerPortfolio)
        {
            try
            {
                var connectionString = Environment.GetEnvironmentVariable("STOCK_TRADING_DB_CONNECTION")
                    ?? null;

                using var connection = new SqlConnection(connectionString ?? GTCDbContext.ConectionString);
                using var command = new SqlCommand("dbo.TransactionSP", connection);

                command.CommandType = CommandType.StoredProcedure;

                // Set parameters for the stored procedure
                command.Parameters.AddWithValue("@semiExecutedOrderID", semiExecutedOrder.ID);
                command.Parameters.AddWithValue("@fullyExecutedOrderID", fullyExecutedOrder.ID);
                command.Parameters.AddWithValue("@semiExecutedOrder_OrderStatus", semiExecutedOrder.OrderStatus);
                command.Parameters.AddWithValue("@semiExecutedOrder_NotExecutedVolume", semiExecutedOrder.NotExecutedVolume);
                command.Parameters.AddWithValue("@fullyExecutedOrder_OrderStatus", fullyExecutedOrder.OrderStatus);
                command.Parameters.AddWithValue("@fullyExecutedOrder_NotExecutedVolume", fullyExecutedOrder.NotExecutedVolume);
                command.Parameters.AddWithValue("@fullyExecutedOrder_IsActive", fullyExecutedOrder.IsActive);
                command.Parameters.AddWithValue("@semiExecutedOrder_IsActive", semiExecutedOrder.IsActive);
                command.Parameters.AddWithValue("@newTransaction_SellOrderID", newTransaction.SellOrder!.ID);
                command.Parameters.AddWithValue("@newTransaction_BuyOrderID", newTransaction.BuyOrder!.ID);
                command.Parameters.AddWithValue("@newTransaction_Price", newTransaction.Price);
                command.Parameters.AddWithValue("@newTransaction_Volume", newTransaction.Volume);
                command.Parameters.AddWithValue("@newTransaction_Value", newTransaction.Value);
                command.Parameters.AddWithValue("@newTransaction_TotalCommission", newTransaction.TotalCommission);

                // Additional parameters for the stored procedure
                command.Parameters.AddWithValue("@sellerUserFinancialID", sellerFinancial.ID);
                command.Parameters.AddWithValue("@sellerTomanBalance", sellerFinancial.TomanBalance);
                command.Parameters.AddWithValue("@sellerBlockedTomanBalance", sellerFinancial.BlockedTomanBalance);

                command.Parameters.AddWithValue("@buyerUserFinancialID", buyerFinancial.ID);
                command.Parameters.AddWithValue("@buyerTomanBalance", buyerFinancial.TomanBalance);
                command.Parameters.AddWithValue("@buyerBlockedTomanBalance", buyerFinancial.BlockedTomanBalance);

                command.Parameters.AddWithValue("@buyerUserPortfolioID", buyerPortfolio.ID);
                command.Parameters.AddWithValue("@buyerUserPortfolioStockID", buyerPortfolio.StockID);
                command.Parameters.AddWithValue("@buyerUserPortfolioVolume", buyerPortfolio.Volume);
                command.Parameters.AddWithValue("@buyerUserPortfolioBlockedVolume", buyerPortfolio.BlockedVolume);

                command.Parameters.AddWithValue("@sellerUserPortfolioID", sellerPortfolio.ID);
                command.Parameters.AddWithValue("@sellerUserPortfolioStockID", sellerPortfolio.StockID);
                command.Parameters.AddWithValue("@sellerUserPortfolioVolume", sellerPortfolio.Volume);
                command.Parameters.AddWithValue("@sellerUserPortfolioBlockedVolume", sellerPortfolio.BlockedVolume);

                connection.Open();
                command.ExecuteNonQuery();
            }
            catch
            {
                throw;
            }

        }



        public Transaction ET_AddTransaction(Guid orderID)
        {

            var existedOrder = _orderRepository.FirstOrDefault(order => order.ID == orderID
            && order.IsActive == true &&
            order.IsVisible == true &&
            order.IsEasyTrade == true
            )!;

            if ( existedOrder == null )
            {
                throw new InvalidOperationException("Order not found");
            }

            existedOrder.OrderStatus = Enums.OrderStatus.Executed;
            existedOrder.NotExecutedVolume = 0;
            existedOrder.IsActive = false;
            existedOrder.DateUpdate = DateTime.Now;

            Transaction response;


            try
            {
                return Make_ET_TransactionAndExecuteOrders(existedOrder);

            }
            catch { throw; }
        }



        private void ExecuteET_TransactionSP(Stock stock, Order ExecutedOrder, Transaction newTransaction,
     UserFinancial buyerFinancial, UserPortfolio buyerPortfolio)
        {
            try
            {
                var connectionString = Environment.GetEnvironmentVariable("STOCK_TRADING_DB_CONNECTION")
                    ?? null;

                using var connection = new SqlConnection(connectionString ?? GTCDbContext.ConectionString);
                using var command = new SqlCommand("dbo.ET_TransactionSP", connection);

                command.CommandType = CommandType.StoredProcedure;

                // Set parameters for the stored procedure
                command.Parameters.AddWithValue("@executedOrderID", ExecutedOrder.ID);
                command.Parameters.AddWithValue("@executedOrder_IsActive", ExecutedOrder.IsActive);
                command.Parameters.AddWithValue("@executedOrder_OrderStatus", ExecutedOrder.OrderStatus);
                command.Parameters.AddWithValue("@executedOrder_NotExecutedVolume", ExecutedOrder.NotExecutedVolume);


                command.Parameters.AddWithValue("@newTransaction_BuyOrderID", newTransaction.BuyOrder?.ID ?? (object)DBNull.Value);
                command.Parameters.AddWithValue("@newTransaction_SellOrderID", newTransaction.SellOrder?.ID ?? (object)DBNull.Value);

                command.Parameters.AddWithValue("@newTransaction_Price", newTransaction.Price);
                command.Parameters.AddWithValue("@newTransaction_Volume", newTransaction.Volume);
                command.Parameters.AddWithValue("@newTransaction_Value", newTransaction.Value);
                command.Parameters.AddWithValue("@newTransaction_TotalCommission", newTransaction.TotalCommission);

                //stock parameters
                command.Parameters.AddWithValue("@stockID", stock.ID);
                command.Parameters.AddWithValue("@stock_Balance", stock.Balance);

                command.Parameters.AddWithValue("@buyerUserFinancialID", buyerFinancial.ID);
                command.Parameters.AddWithValue("@buyerTomanBalance", buyerFinancial.TomanBalance);
                command.Parameters.AddWithValue("@buyerBlockedTomanBalance", buyerFinancial.BlockedTomanBalance);

                command.Parameters.AddWithValue("@buyerUserPortfolioID", buyerPortfolio.ID);
                command.Parameters.AddWithValue("@buyerUserPortfolioStockID", buyerPortfolio.StockID);
                command.Parameters.AddWithValue("@buyerUserPortfolioVolume", buyerPortfolio.Volume);
                command.Parameters.AddWithValue("@buyerUserPortfolioBlockedVolume", buyerPortfolio.BlockedVolume);


                connection.Open();
                command.ExecuteNonQuery();
            }
            catch
            {
                throw;
            }

        }

    }
}