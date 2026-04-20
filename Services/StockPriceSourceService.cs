using Azure.Core;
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
using System.Net.NetworkInformation;
using System.Security.Claims;
using System.Text;
using System.Threading.Tasks;
using Variables;
using static Variables.Enums;


namespace Services
{
    public class StockPriceSourceService
    {
        private readonly JwtService _jwtService;
        //private readonly IRepository<User> _userRepository;
        private readonly IRepository<StockPriceSource> _stockPriceSourceRepository;

        public StockPriceSourceService(
            JwtService jwtService, 
            //IRepository<User> userRepository, 
            IRepository<StockPriceSource> stockPriceSrouceRepository
            )
        {
            //_userRepository = userRepository;
            _stockPriceSourceRepository = stockPriceSrouceRepository;
            _jwtService = jwtService;
        }

        public StockPriceSource? GetStockPriceSource(Guid? ID = null, string? code = null)
        {
            if (ID == null && code == null)
            {
                throw new InvalidOperationException("ID and Code for StockPriceSource must not be empty simultaneously");
            }

            StockPriceSource? stockPriceSource;

            if (ID != null)
            {
                stockPriceSource = _stockPriceSourceRepository.FirstOrDefault(s => s.ID == ID && s.IsVisible);
                return stockPriceSource;
                //?? throw new InvalidOperationException("Stock Price Source not found");
            }
            else
            {
                stockPriceSource = _stockPriceSourceRepository.FirstOrDefault(s => s.Code == code && s.IsVisible);
                return stockPriceSource;
                //?? throw new InvalidOperationException("Stock Price Source not found");
            }
        }

        public List<StockPriceSource> GetStockPriceSources()
        {
            var sources = _stockPriceSourceRepository.Where(source => source.IsVisible == true);

            return sources;
        }

        public StockPriceSource AddStockPriceSource(StockPriceSourceAddRequest stockRequest)
        {
            var stockPriceSource = _stockPriceSourceRepository.Insert(new StockPriceSource
            {
                SourceUrl = stockRequest.SourceUrl,
                Name = stockRequest.Name,
                Code = stockRequest.Code,
                Price = stockRequest.Price,
            });

            return stockPriceSource;
        }

        public StockPriceSource EditStockPriceSource(StockPriceSourceEditRequest requestStock)
        {
            var existedstock = _stockPriceSourceRepository.FirstOrDefault(_ => _.ID == requestStock.ID && _.IsVisible == true)
                ?? throw new InvalidOperationException("Stock Price Source not found");

            existedstock.SourceUrl = requestStock.SourceUrl ?? existedstock.SourceUrl;
            existedstock.Name = requestStock.Name ?? existedstock.Name;
            existedstock.Code = requestStock.Code ?? existedstock.Code;
            existedstock.Price = requestStock.Price ?? existedstock.Price;

            _stockPriceSourceRepository.Update(existedstock);

            return existedstock;
        }

        public StockPriceSource DeleteStockPriceSource(Guid stockID)
        {
            var stock = _stockPriceSourceRepository.FirstOrDefault(s => s.ID == stockID)
                ?? throw new InvalidOperationException("Stock Price Source not found");

            var deletedStock = _stockPriceSourceRepository.Delete(stock);

            return stock;
        }
    }
}
