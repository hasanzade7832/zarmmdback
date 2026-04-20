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
    public class UserCardController : Controller
    {
        private readonly IRepository<User> _userRepository;
        private readonly UserCardService _userCardService;

        public UserCardController(IRepository<User> userRepository, UserCardService userCardService)
        {
            _userRepository = userRepository;
            _userCardService = userCardService;
        }

        [Authorize]
        [HttpGet]
        [Route("[action]")]
        public ActionResult<List<UserCardInfo>> UserCards()
        {
            try
            {
                var username = User?.Identity?.Name;
                var user = _userRepository.FirstOrDefault(u => u.MobileNumber == username && u.IsVisible == true);

                var userCardsList = _userCardService.UserCardsList(user!.ID);

                var responseCardsList = new List<UserCardInfo>();

                if (userCardsList == null || userCardsList.Count == 0)
                {
                    return responseCardsList;
                }

                foreach (var card in userCardsList)
                {
                    responseCardsList.Add(ConvertModelService.ToDes<UserCard, UserCardInfo>(card));
                }

                return Ok(responseCardsList);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [Authorize]
        [HttpPost]
        [Route("[action]")]
        public ActionResult<UserCardInfo> AddCard(AddUserCardRequest request)
        {
            try
            {
                var username = User?.Identity?.Name;
                var user = _userRepository.FirstOrDefault(u => u.MobileNumber == username && u.IsVisible == true);

                var response = _userCardService.AddUserCard(user!.ID, request.CardNumber);

                var responseObject = ConvertModelService.ToDes<UserCard, UserCardInfo>(response);
                return Ok(responseObject);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [Authorize]
        [HttpPost]
        [Route("[action]")]
        public ActionResult<UserCardInfo> DeleteCard(DeleteUserCardRequest request)
        {
            try
            {
                var username = User?.Identity?.Name;
                var user = _userRepository.FirstOrDefault(u => u.MobileNumber == username && u.IsVisible == true);

                var deletedUserCard = _userCardService.DeleteUserCard(request.CardID, user!.ID);

                var reponse = ConvertModelService.ToDes<UserCard, UserCardInfo>(deletedUserCard);

                return Ok(reponse);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }
    }
}