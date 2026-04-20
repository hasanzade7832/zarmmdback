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
using System.Security.Claims;
using System.Text;
using System.Threading.Tasks;
using Variables;
using static Variables.Enums;


namespace Services
{
    public class UserPortfolioService
    {
        private readonly IRepository<Stock> _stockRepository;
        private readonly IRepository<UserPortfolio> _userPortfolioRepository;

        public UserPortfolioService(IRepository<UserPortfolio> userPortfolioRepository, IRepository<Stock> stockRepository)
        {
            _userPortfolioRepository = userPortfolioRepository;
            _stockRepository = stockRepository;
        }

        public UserPortfolio InitializeUserPortfolio(Guid userID, Guid stockID)
        {
            var newUserPortfolio = new UserPortfolio
            {
                StockID = stockID,
                Volume = 0,
                BlockedVolume = 0,
                UserID = userID
            };

            _userPortfolioRepository.Insert(newUserPortfolio);

            return newUserPortfolio;
        }

        public UserPortfolio? GetUserPortfolio(Guid userID, Guid stockID,
            bool generateIfNotFound = false)
        {
            var userPortfolio = _userPortfolioRepository.FirstOrDefault(p => p.UserID == userID && p.StockID == stockID
                && p.IsVisible == true);

            if (userPortfolio == null && generateIfNotFound == true)
            {
                userPortfolio = new UserPortfolio
                {
                    StockID = stockID,
                    Volume = 0,
                    BlockedVolume = 0,
                    UserID = userID,
                };
                _userPortfolioRepository.Insert(userPortfolio);

                return userPortfolio;
            }
            else if (userPortfolio != null)
            {
                return userPortfolio;
            }

            else
            {
                return null;
                //throw new InvalidOperationException("User Portfolio for this stock not found");
            }
        }

        public List<UserPortfolio?> GetUserPortfolios(Guid userID)
        {
            var userPortfolios = _userPortfolioRepository.Where(p => p.UserID == userID && p.IsVisible == true);

            return [.. userPortfolios];
        }

        public UserPortfolio AddVolume(Guid userID, Guid StockID, double volume)
        {
            var userPortfolio = GetUserPortfolio(userID, StockID, true)!;

            userPortfolio.Volume += volume;

            _userPortfolioRepository.Update(userPortfolio);

            return userPortfolio;
        }

        public UserPortfolio AddToBlockedVolume(Order order, UserPortfolio userPortfolio)
        {
            userPortfolio.Volume -= order.Volume; //??
            userPortfolio.BlockedVolume += order.Volume;

            _userPortfolioRepository.Update(userPortfolio);

            return userPortfolio;
        }
    }
}
