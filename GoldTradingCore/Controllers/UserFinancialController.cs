using DataAccess;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using static System.Runtime.InteropServices.JavaScript.JSType;
using DM.Models;
using BM;
using Services;
using Microsoft.VisualStudio.Web.CodeGenerators.Mvc.Templates.BlazorIdentity.Pages;
using Azure.Core;
using Microsoft.EntityFrameworkCore;
using NuGet.Protocol.Plugins;
using Variables;
using Azure;
using Microsoft.AspNetCore.Authorization;
using Microsoft.CodeAnalysis.CSharp.Syntax;


namespace StockApiGTC.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class UserFinancialController : Controller
    {
        private readonly IRepository<User> _userRepository;
        private readonly UserFinancialService _userFinancialService;
        private readonly MoneyTransactionService _moneyTransactionService;

        public UserFinancialController(IRepository<User> userRepository, 
            UserFinancialService userFinancialService,
            MoneyTransactionService moneyTransactionService)
        {
            _userRepository = userRepository;
            _userFinancialService = userFinancialService;
            _moneyTransactionService = moneyTransactionService;
        }

        [Authorize]
        [HttpGet]
        [Route("[action]")]
        public ActionResult<UserFinancialInfo> GetUserFinancialInfo()
        {
            try
            {
                var username = User?.Identity?.Name;
                var user = _userRepository.FirstOrDefault(u => u.MobileNumber == username && u.IsVisible == true);

                var userFinancial =_userFinancialService.GetUserFinancial(user!.ID);

                var response = ConvertModelService.ToDes<UserFinancial, UserFinancialInfo>(userFinancial);

                return Ok(response);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [Authorize]
        [HttpPost]
        [Route("[action]")]
        public ActionResult<UserFinancialDepositResponse> GenerateDepositUrl(UserFinancialRequest request)
        {
            try
            {
                var username = User?.Identity?.Name;
                var user = _userRepository.FirstOrDefault(u => u.MobileNumber == username && u.IsVisible == true);





                // After SUCCESS Deposit
                var userFinancial = _userFinancialService.GetUserFinancial(user!.ID);
                _moneyTransactionService.AddMoneyTransaction(userFinancial.ID, request.CardID,
                    request.TomanAmount,
                    Enums.MoneyTransactionType.Deposit);

                var responseObject = _userFinancialService.GenerateDepositUrl(user!.ID, request.CardID, request.TomanAmount);

                return Ok(responseObject);

            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        // Some Other Deposit Bank Operations Must Be Done

        [Authorize]
        [HttpPost]
        [Route("[action]")]
        public ActionResult<UserFinancialDepositCheckResultResponse> CheckDepositStatus(UserFinancialDepositCheckResultRequest request)
        {
            try
            {
                var username = User?.Identity?.Name;
                var user = _userRepository.FirstOrDefault(u => u.MobileNumber == username && u.IsVisible == true);

                var result = _userFinancialService.CheckDepositResult(request.MoneyTransactionID);

                return Ok(new UserFinancialDepositCheckResultResponse { TransactionStatus = result });

            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [Authorize]
        [HttpPost]
        [Route("[action]")]
        public ActionResult<Enums.MoneyTransactionStatus> Withdraw(UserFinancialRequest request)
        {
            try
            {
                var username = User?.Identity?.Name;
                var user = _userRepository.FirstOrDefault(u => u.MobileNumber == username && u.IsVisible == true);

                var result = _userFinancialService.Withdraw(user!.ID, request.CardID, request.TomanAmount);





                // After SUCCESS withdraw
                var userFinancial = _userFinancialService.GetUserFinancial(user.ID);
                _moneyTransactionService.AddMoneyTransaction(userFinancial.ID, request.CardID, 
                    request.TomanAmount, 
                    Enums.MoneyTransactionType.Withdraw);

                return Ok(result);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }
    }
}
