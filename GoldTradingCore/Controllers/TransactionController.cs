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
    public class TransactionController : Controller
    {
        private readonly IRepository<User> _userRepository;
        private readonly TransactionService _transactionService;


        public TransactionController(IRepository<User> userRepository, TransactionService transactionService)
        {
            _userRepository = userRepository;
            _transactionService = transactionService;
        }

        [Authorize]
        [HttpGet]
        [Route("[action]")]
        public ActionResult<List<TransactionInfo>> GetUserTransactions()
        {
            try
            {
                var username = User?.Identity?.Name;
                var user = _userRepository.FirstOrDefault(u => u.MobileNumber == username && u.IsVisible == true);

                var userTransactions = _transactionService.UserTransactions(user!.ID);

                var responseTransactionsList = new List<TransactionInfo>();

                if (userTransactions == null || userTransactions.Count == 0)
                {
                    return responseTransactionsList;
                }

                foreach (var transaction in userTransactions)
                {
                    responseTransactionsList.Add(ConvertModelService.ToDes<Transaction, TransactionInfo>(transaction));
                }

                return Ok(responseTransactionsList);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }
    }
}
