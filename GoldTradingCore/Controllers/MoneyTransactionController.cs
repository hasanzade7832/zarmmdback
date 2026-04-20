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


namespace StockApiGTC.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class MoneyTransactionController : Controller
    {
        private readonly IRepository<User> _userRepository;
        private readonly MoneyTransactionService _moneyTransactionService;

        public MoneyTransactionController(IRepository<User> userRepository, MoneyTransactionService moneyTransactionService)
        {
            _userRepository = userRepository;
            _moneyTransactionService = moneyTransactionService;
        }

        [Authorize]
        [HttpGet]
        [Route("[action]")]
        public ActionResult<List<MoneyTransactionInfo>> UserMoneyTransactions()
        {
            try
            {
                var username = User?.Identity?.Name;
                var user = _userRepository.FirstOrDefault(u => u.MobileNumber == username && u.IsVisible == true);

                var moneyTransactionsList = _moneyTransactionService.UserMoneyTransactions(user!.ID);

                var responseMoneyTransactionsList = new List<MoneyTransactionInfo>();

                if (moneyTransactionsList == null || moneyTransactionsList.Count == 0)
                {
                    return responseMoneyTransactionsList;
                }

                foreach (var card in moneyTransactionsList)
                {
                    responseMoneyTransactionsList.Add(ConvertModelService.ToDes<MoneyTransaction, MoneyTransactionInfo>(card));
                }

                return Ok(responseMoneyTransactionsList);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }
    }
}