using BM;
using DataAccess;
using DM.Models;
using Microsoft.Data.SqlClient;
using System.Data;
using System.Data.SqlTypes;
using Variables;
using static Variables.Enums;


namespace Services
{
    public class OrderService
    {
        private readonly IRepository<Order> _orderRepository;
        private readonly IRepository<Stock> _stockRepository;
        private readonly IRepository<UserFinancial> _userFinancialRepository;
        private readonly IRepository<UserPortfolio> _userPortfolioRepository;

        private readonly GTCDbContext _gtcDbContext;

        public OrderService(IRepository<Order> orderRepository, IRepository<Stock> stockRepository,
            IRepository<UserFinancial> userFinancialRepository, IRepository<UserPortfolio> userPortfolioRepository)
        {
            _orderRepository = orderRepository;
            _stockRepository = stockRepository;
            _userFinancialRepository = userFinancialRepository;
            _userPortfolioRepository = userPortfolioRepository;
        }

        public Order GetOrderInfo(Guid orderId)
        {
            var order = _orderRepository.FirstOrDefault(order => order.ID == orderId && order.IsVisible == true);
            if (order == null)
            {
                throw new InvalidOperationException("Order not found");
            }

            return order;
        }

        public List<Order> GetOrders(
            Guid? stockID = null,
            OrderSide? orderSide = null,
            bool? isActive = null,
            bool? isVisible = true,
            int? numberOfOrders = null)
        {
            var query = _orderRepository.AsQueryable;

            if (stockID.HasValue)
                query = query.Where(order => order.StockID == stockID.Value);

            if (orderSide.HasValue)
                query = query.Where(order => order.OrderSide == orderSide.Value);

            if (isActive.HasValue)
                query = query.Where(order => order.IsActive == isActive.Value);

            if (isVisible.HasValue)
                query = query.Where(order => order.IsVisible == isVisible.Value);

            query = query.OrderByDescending(order => order.Volume);

            if (numberOfOrders.HasValue)
                query = query.Take(numberOfOrders.Value);

            return [.. query];
        }

        public async Task<PagedResult<Order>> GetPagedOrdersAsync(
            int page = 1,
            int pageSize = 10,
            CancellationToken cancellationToken = default,
            Guid? stockID = null,
            OrderSide? orderSide = null,
            bool? isActive = null,
            bool? isVisible = true
            )
        {
            var query = _orderRepository.Query();

            if (stockID.HasValue)
                query = query.Where(order => order.StockID == stockID.Value);

            if (orderSide.HasValue)
                query = query.Where(order => order.OrderSide == orderSide.Value);

            if (isActive.HasValue)
                query = query.Where(order => order.IsActive == isActive.Value);

            if (isVisible.HasValue)
                query = query.Where(order => order.IsVisible == isVisible.Value);

            query = query.OrderByDescending(order => order.Volume);

            return await query.ToPagedResultAsync(page, pageSize, cancellationToken);
        }

        public List<Order> GetStoreOrders(
            Guid? stockID = null,
            Guid? userID = null,
            OrderSide? orderSide = null,
            bool? isActive = null,
            bool? isVisible = true,
            bool? isEasyTrade = true,
            int? numberOfOrders = null
            )
        {
            var query = _orderRepository.AsQueryable;

            if (stockID.HasValue)
                query = query.Where(order => order.StockID == stockID.Value);

            if (userID.HasValue)
                query = query.Where(order => order.UserID == userID.Value);

            if (orderSide.HasValue)
                query = query.Where(order => order.OrderSide == orderSide.Value);

            if (isActive.HasValue)
                query = query.Where(order => order.IsActive == isActive.Value);

            if (isVisible.HasValue)
                query = query.Where(order => order.IsVisible == isVisible.Value);

            if (isVisible.HasValue)
                query = query.Where(order => order.IsEasyTrade == isEasyTrade.Value);


            query = query.OrderByDescending(order => order.DateCreate);

            if (numberOfOrders.HasValue)
                query = query.Take(numberOfOrders.Value);

            return [.. query];
        }



        public Dictionary<string, Order> ETPerformAddingOrder(
            User user, 
            AddOrder addingOrder,
            UserFinancial userFinancial,
            UserPortfolio userPortfolio,
            bool isEdit = false,
            bool isEasyTrade = true)
        {
            Order addedOrder;

            var orderStock = _stockRepository.FirstOrDefault(stock => stock.ID == addingOrder.StockID && stock.IsVisible == true)
                ?? throw new InvalidOperationException("Stock not found");

            if (orderStock.Status == StockStatus.Deactive)
            {
                throw new InvalidOperationException("Order stock is deactive");
            }


            if (addingOrder.OrderSide == OrderSide.Buy && orderStock.Status != StockStatus.BuyAndSell
                && orderStock.Status != StockStatus.OnlyBuy)
            {
                throw new InvalidOperationException("Invalid Order"); 
            }

            if (addingOrder.OrderSide == OrderSide.Sell && orderStock.Status != StockStatus.BuyAndSell 
                && orderStock.Status != StockStatus.OnlySell)
            {
                throw new InvalidOperationException("Invalid Order");
            }

            if (addingOrder.OrderSide == OrderSide.Buy)
            {
                if (addingOrder.Price * addingOrder.Volume > userFinancial.TomanBalance)
                {
                    throw new InvalidOperationException("Not enough balance");
                }

                addedOrder = AddOrder(isEasyTrade, addingOrder, user!.ID, userFinancial, userPortfolio, isEdit);
            }

            //if (addingOrder.OrderSide == OrderSide.Sell)
            else
            {

        //        if (addingOrder.Volume > userPortfolio.Volume)
        //        {
        //            throw new InvalidOperationException("Not enough portfolio volume for this stock");
        //        }

                addedOrder = AddOrder(isEasyTrade, addingOrder, user!.ID, userFinancial, userPortfolio, isEdit);
            }

            return new Dictionary<string, Order> {
                        { "addedOrder", addedOrder},
            };
        }


        public Order RejectOrder(OrderInfo order)
        {
            var rejetedOrder = CancelOrder(order.ID, isEdit: false, isEasyTrade: true);

            return rejetedOrder;
        }


        public Dictionary<string, Order> PerformAddingOrder(User user, AddOrder addingOrder,
            UserFinancial userFinancial,
            UserPortfolio userPortfolio,
            bool isEdit = false)
        {
            Order addedOrder;
            Order? executionOrder;

            if (addingOrder.OrderSide == Enums.OrderSide.Buy)
            {
                if (addingOrder.Price * addingOrder.Volume > userFinancial.TomanBalance)
                {
                    throw new InvalidOperationException("Not enough balance");
                }

                addedOrder = AddOrder(false, addingOrder, user!.ID, userFinancial, userPortfolio, isEdit);

                executionOrder = _orderRepository.FirstOrDefault(o => o.OrderSide == Enums.OrderSide.Sell
                        && o.Price == addedOrder.Price && o.IsActive == true && o.IsVisible == true);
            }
            else // (request.OrderSide == Enums.OrderSide.Sell)
            {
                if (userPortfolio == null)
                {
                    throw new InvalidOperationException("User portfolio not found for this stock");
                }

                if (addingOrder.Volume > userPortfolio.Volume)
                {
                    throw new InvalidOperationException("Not enough portfolio volume for this stock");
                }

                addedOrder = AddOrder(false, addingOrder, user!.ID, userFinancial, userPortfolio, isEdit);

                executionOrder = _orderRepository.FirstOrDefault(o => o.OrderSide == Enums.OrderSide.Buy
                && o.Price == addedOrder.Price && o.IsActive == true && o.IsVisible == true);
            }

            // Execute Match Orders
            if (addedOrder != null && executionOrder != null)
            {
                if (addedOrder.OrderSide == Enums.OrderSide.Buy)
                    return new Dictionary<string, Order> {
                        { "addedOrder", addedOrder},
                        { "buyOrder", addedOrder},
                        { "sellOrder", executionOrder}
                    };
                else
                    return new Dictionary<string, Order> {
                        { "addedOrder", addedOrder},
                        { "buyOrder", executionOrder},
                        { "sellOrder", addedOrder}
                    };
            }

            return new Dictionary<string, Order> {
                        { "addedOrder", addedOrder!},
            };
        }

        public Order AddOrder(bool isEasyTrade, AddOrder order, Guid UserID, UserFinancial? userFinancial, UserPortfolio? userPortfolio, bool isEdit = false)
        {
            var orderStock = _stockRepository.FirstOrDefault(stock => stock.ID == order.StockID && stock.IsVisible == true)
                ?? throw new InvalidOperationException("Stock not found");

            var addingStatus = OrderStatus.Added;
            if (isEdit == true)
                addingStatus = OrderStatus.CreatedEdit;

            var newOrder = new Order
            {
                ID = Guid.NewGuid(),
                OrderSide = order.OrderSide,
                OrderStatus = addingStatus,
                StockID = orderStock.ID,
                Volume = order.Volume,
                NotExecutedVolume = order.Volume,
                Price = order.Price,
                Value = order.Price * order.Volume,
                IsActive = true,
                CommissionToman = orderStock.CommissionTomanBase,
                UserID = UserID,
                IsEasyTrade = isEasyTrade,
            };

            if (order.OrderSide == OrderSide.Buy)
            {
                userFinancial!.TomanBalance -= newOrder.Value;
                userFinancial.BlockedTomanBalance += newOrder.Value;
            }
            else if (order.OrderSide == OrderSide.Sell)
            {
                userPortfolio!.Volume -= newOrder.Volume;
                userPortfolio.BlockedVolume += newOrder.Volume;
            }

            return ExecuteAddOrderSP(newOrder, userFinancial!, userPortfolio!);
        }

        public Order ExecuteAddOrderSP(Order order, UserFinancial userFinancial, UserPortfolio userPortfolio)
        {
            try
            {
                var connectionString = Environment.GetEnvironmentVariable("STOCK_TRADING_DB_CONNECTION")
                    ?? null;

                using var connection = new SqlConnection(connectionString ?? GTCDbContext.ConectionString);
                using var command = new SqlCommand("dbo.OrderSP", connection);

                command.CommandType = CommandType.StoredProcedure;

                // GETTING THIS ERROR: Procedure or function OrderSP has too many arguments specified.
                command.Parameters.AddWithValue("@userFinancialID", userFinancial.ID);
                command.Parameters.AddWithValue("@userPortfolioID", userPortfolio.ID);

                command.Parameters.AddWithValue("@userFinancialTomanBalance", userFinancial.TomanBalance);
                command.Parameters.AddWithValue("@userFinancialBlockedTomanBalance", userFinancial.BlockedTomanBalance);

                command.Parameters.AddWithValue("@userPortfolioStockID", userPortfolio.StockID);
                command.Parameters.AddWithValue("@userPortfolioVolume", userPortfolio.Volume);
                command.Parameters.AddWithValue("@userPortfolioBlockedVolume", userPortfolio.BlockedVolume);

                //command.Parameters.AddWithValue("@orderExecutedDate", order.ExecutedDate);

                command.Parameters.AddWithValue("@orderID", order.ID);
                command.Parameters.AddWithValue("@orderSide", order.OrderSide);
                command.Parameters.AddWithValue("@orderStatus", order.OrderStatus);
                command.Parameters.AddWithValue("@orderStockID", order.StockID);
                command.Parameters.AddWithValue("@orderVolume", order.Volume);
                command.Parameters.AddWithValue("@orderNotExecutedVolume", order.NotExecutedVolume);
                command.Parameters.AddWithValue("@orderPrice", order.Price);
                command.Parameters.AddWithValue("@orderValue", order.Value);
                command.Parameters.AddWithValue("@orderIsActive", order.IsActive);
                command.Parameters.AddWithValue("@orderCommissionToman", order.CommissionToman);
                command.Parameters.AddWithValue("@orderUserID", order.UserID);
                command.Parameters.AddWithValue("@orderIsEasyTrade", order.IsEasyTrade);

                connection.Open();

                // Execute the stored procedure and read the result
                using (var reader = command.ExecuteReader())
                {
                    if (reader.Read())
                    {
                        // Map the data from the reader to the Order object
                        var addedOrder = new Order
                        {
                            ID = order.ID,
                            Volume = order.Volume,
                            NotExecutedVolume = order.NotExecutedVolume,
                            Price = order.Price,
                            Value = order.Value,
                            OrderSide = order.OrderSide,
                            StockID = order.StockID,
                            IsVisible = true,
                            IsActive = true,
                            UserID = order.UserID,
                            CommissionToman = order.CommissionToman,
                            OrderStatus = order.OrderStatus,
                            IsEasyTrade = order.IsEasyTrade,
                        };
                        return addedOrder;
                    }
                }
            }
            catch
            {
                throw;
            }
            return null;
        }

        public Order EditOrder(User user, EditOrder editingOrder, UserFinancial userFinancial, UserPortfolio userPortfolio)
        {
            try
            {
                var order = _orderRepository.FirstOrDefault(o => o.ID == editingOrder.OrderID && o.IsVisible == true)
                ?? throw new InvalidOperationException("Order not found");

                if (order.IsActive == false)
                {
                    throw new InvalidOperationException("Order is not active");
                }

                CancelOrder(order.ID, isEdit: true);

                var newOrder = new AddOrder
                {
                    OrderSide = order.OrderSide,
                    StockID = order.StockID ?? Guid.Empty,
                    Volume = editingOrder.Volume ?? order.Volume,
                    Price = editingOrder.Price ?? order.Price,
                };

                PerformAddingOrder(user, newOrder, userFinancial, userPortfolio, isEdit: true);

                return order;
            }
            catch (Exception) { throw; }
        }

        public Order CancelOrder(Guid orderID, bool isEdit = false, bool isEasyTrade = false)
        {
            try
            {
                var order = _orderRepository.FirstOrDefault(o => o.ID == orderID && o.IsVisible == true)
                ?? throw new InvalidOperationException("Order not found or is inactive");

                if (order.IsActive == false)
                {
                    throw new InvalidOperationException("Order is inactive");
                }

                if (order.OrderStatus == OrderStatus.Canceled)
                {
                    throw new InvalidOperationException("Order is  canceled");
                }

                order.IsActive = false;

                if (isEdit == false && isEasyTrade == false)
                    order.OrderStatus = OrderStatus.Canceled;

                if (isEdit == false && isEasyTrade == true)
                    order.OrderStatus = OrderStatus.Rejected;
                else
                {
                    order.OrderStatus = OrderStatus.ClosedEdit;
                }

                var userFinancial = _userFinancialRepository.FirstOrDefault(uf => uf.UserID == order.UserID && uf.IsVisible == true)
                    ?? throw new InvalidOperationException("User Financial not found");
                var userPortfolio = _userPortfolioRepository.FirstOrDefault(up => up.UserID == order.UserID && up.IsVisible == true)
                    ?? throw new InvalidOperationException("User Portfolio not found");

                if (order.OrderSide == OrderSide.Buy)
                {
                    userFinancial.TomanBalance += order.NotExecutedVolume * order.Price;
                    userFinancial.BlockedTomanBalance -= order.NotExecutedVolume * order.Price;
                }
                else //(order.OrderSide == OrderSide.Sell)
                {
                    userPortfolio.Volume += order.NotExecutedVolume;
                    userPortfolio.BlockedVolume -= order.NotExecutedVolume;
                }

                var connectionString = Environment.GetEnvironmentVariable("STOCK_TRADING_DB_CONNECTION")
                        ?? null;
                using var connection = new SqlConnection(connectionString ?? GTCDbContext.ConectionString);
                using var command = new SqlCommand("dbo.CancelOrderSP", connection);

                command.CommandType = CommandType.StoredProcedure;

                command.Parameters.AddWithValue("@orderID", order.ID);
                command.Parameters.AddWithValue("@orderIsActive", order.IsActive);
                command.Parameters.AddWithValue("@orderStatus", order.OrderStatus);

                command.Parameters.AddWithValue("@userFinancialID", userFinancial.ID);
                command.Parameters.AddWithValue("@userPortfolioID", userPortfolio.ID);

                command.Parameters.AddWithValue("@userFinancialTomanBalance", userFinancial.TomanBalance);
                command.Parameters.AddWithValue("@userFinancialBlockedTomanBalance", userFinancial.BlockedTomanBalance);

                command.Parameters.AddWithValue("@userPortfolioVolume", userPortfolio.Volume);
                command.Parameters.AddWithValue("@userPortfolioBlockedVolume", userPortfolio.BlockedVolume);

                connection.Open();
                command.ExecuteNonQuery();

                return order;
            }
            catch (Exception) { throw; }
        }

        public List<Order> UserOrdersList(Guid userID)
        {
            var userOrdersList = _orderRepository.Where(order => order.UserID == userID && order.IsVisible == true);

            return [.. userOrdersList];
        }

        public async Task<PagedResult<Order>> GetPagedUserOrdersListAsync(Guid userID, int page, int pageSize, CancellationToken cancellationToken)
        {
            var query = _orderRepository
                .Query()
                .Where(order => order.UserID == userID && order.IsVisible == true);

            return await query.ToPagedResultAsync(page, pageSize, cancellationToken);
        }

        public List<Order> UserOpenOrdersList(Guid userID)
        {
            var userOrdersList = _orderRepository.Where(order => order.UserID == userID && order.IsActive == true && order.IsVisible == true);

            return [.. userOrdersList];
        }

        public async Task<PagedResult<Order>> GetPagedUserOpenOrdersListAsync(Guid userID, int page, int pageSize, CancellationToken cancellationToken)
        {
            var query = _orderRepository
                .Query()
                .Where(order => order.UserID == userID && order.IsActive == true && order.IsVisible == true);

            return await query.ToPagedResultAsync(page, pageSize, cancellationToken);
        }
    }
}
