using Azure.Core;
using BM;
using DataAccess;
using DM;
using DM.Models;
using Microsoft.IdentityModel.Tokens;
using Microsoft.VisualBasic;
using System;
using System.Collections;
using System.Collections.Generic;
using System.IdentityModel.Tokens.Jwt;
using System.Linq;
using System.Net.Http.Headers;
using System.Net.NetworkInformation;
using System.Security.Claims;
using System.Text;
using System.Threading.Tasks;
using Variables;
using static Variables.Enums;


namespace Services
{
    public class StockService
    {
        private readonly IRepository<User> _userRepository;
        private readonly IRepository<Stock> _stockRepository;
        private readonly IRepository<StockPriceSource> _stockPriceSourceRepository;
        private readonly JwtService _jwtService;

        public StockService(IRepository<User> userRepository, JwtService jwtService,
            IRepository<Stock> stockRepository,
            IRepository<StockPriceSource> stockPriceSourceRepository)
        {
            _userRepository = userRepository;
            _stockRepository = stockRepository;
            _jwtService = jwtService;
            _stockPriceSourceRepository = stockPriceSourceRepository;
        }

        public Stock GetStock(Guid stockID)
        {
            var stock = _stockRepository.FirstOrDefault(s => s.ID == stockID);

            return stock ?? throw new InvalidOperationException("Stock not found");
        }

        public List<Stock> GetStocksByPriceSource(Guid stockPriceSourceID)
        {
            var stocksList = _stockRepository.Where(s => s.PriceSourceID == stockPriceSourceID && s.IsVisible == true);

            return stocksList;
        }
        
        public List<Stock> GetStocksList()
        {
            var stocksList = _stockRepository.Where(s => s.IsVisible == true);

            return [.. stocksList];
        }

        public async Task<PagedResult<Stock>> GetPagedStocksListAsync(int page, int pageSize, CancellationToken cancellationToken)
        {
            var query = _stockRepository
                .Query()
                .Where(s => s.IsVisible == true);

            return await query.ToPagedResultAsync(page, pageSize, cancellationToken);
        }

        public Stock AddStock(Stock stockRequest)
        {
            _stockRepository.Insert(stockRequest);

            return stockRequest;
        }

        public Stock EditStock(EditStockRequest stock)
        {
            var existedstock = _stockRepository.FirstOrDefault(_ => _.ID == stock.ID && _.IsVisible == true)
                ?? throw new InvalidOperationException("Stock not found");

            var minPrice = stock.MinPrice ?? existedstock.MinPrice;
            var maxPrice = stock.MaxPrice ?? existedstock.MaxPrice;

            //if (stock.Price < minPrice)
            //{
            //    throw new InvalidOperationException("Price must be greater than MinPrice");
            //}

            //if (stock.Price > maxPrice)
            //{
            //    throw new InvalidOperationException("Price must be less than MaxPrice");
            //}

            if (stock.PriceSourceID != null && existedstock.PriceSourceID != stock.PriceSourceID)
            {
                var stockPrice = _stockPriceSourceRepository.FirstOrDefault(s => s.ID == stock.PriceSourceID && s.IsVisible).Price;
                existedstock.Price = stock.Price ?? existedstock.Price;
            }
            else
            {
                existedstock.Price = stock.Price ?? existedstock.Price;
            }

            existedstock.Name = stock.Name ?? existedstock.Name;
            existedstock.Description = stock.Description ?? existedstock.Description;
            existedstock.PriceStep = stock.PriceStep ?? existedstock.PriceStep;
            existedstock.DiffPriceStep = stock.DiffPriceStep ?? existedstock.DiffPriceStep;
            existedstock.MinPrice = stock.MinPrice ?? existedstock.MinPrice;
            existedstock.MaxPrice = stock.MaxPrice ?? existedstock.MaxPrice;
            existedstock.DiffBuyPrice = stock.DiffBuyPrice ?? existedstock.DiffBuyPrice;
            existedstock.DiffSellPrice = stock.DiffSellPrice ?? existedstock.DiffSellPrice;
            existedstock.MinVoume = stock.MinVoume ?? existedstock.MinVoume;
            existedstock.MaxVoume = stock.MaxVoume ?? existedstock.MaxVoume;
            existedstock.Mode = stock.Mode ?? existedstock.Mode;
            existedstock.Status = stock.Status ?? existedstock.Status;
            existedstock.TradingMode = stock.TradingMode ?? existedstock.TradingMode;
            existedstock.UnitPriceRatio = stock.UnitPriceRatio ?? existedstock.UnitPriceRatio;
            existedstock.DecimalNumber = stock.DecimalNumber ?? existedstock.DecimalNumber;
            existedstock.MaxAutoMin = stock.MaxAutoMin ?? existedstock.MaxAutoMin;
            existedstock.Balance = stock.Balance ?? existedstock.Balance;
            existedstock.CommissionTomanBase = stock.CommissionTomanBase ?? existedstock.CommissionTomanBase;
            existedstock.CommissionGoldBase = stock.CommissionGoldBase ?? existedstock.CommissionGoldBase;
            existedstock.CommissionTradeBase = stock.CommissionTradeBase ?? existedstock.CommissionTradeBase;
            existedstock.PriceSourceID = stock.PriceSourceID ?? existedstock.PriceSourceID;

            _stockRepository.Update(existedstock);
            return existedstock;
        }

        public Stock DeleteStock(Guid stockID)
        {
            var stock = _stockRepository.FirstOrDefault(s => s.ID == stockID)
                ?? throw new InvalidOperationException("Stock not found");

            var deletedStock = _stockRepository.Delete(stock);

            return stock;
        }
    }
}
