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


namespace StockApiGTC.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AuthenticationController : Controller
    {
        private readonly AuthenticationService _authenticationService;
        private readonly UserFinancialService _userFinancialService;

        public AuthenticationController(AuthenticationService authenticationService, UserFinancialService userFinancialService)
        {
            _authenticationService = authenticationService;
            _userFinancialService = userFinancialService;
        }

        [HttpPost]
        [Route("[action]")]
        //public ActionResult<UserBaseAuthenticationResponse> Register(UserBaseAuthenticationRequest request)
        public ActionResult<string> Register(UserBaseAuthenticationRequest request)
        {
            try
            {
                var user = _authenticationService.Register(request.MobileNumber, request.Password);


                _userFinancialService.InitializeUserFinancial(user.ID);

                var responseObject = ConvertModelService.ToDes<User, UserBaseAuthenticationResponse>(user);

                return Ok(responseObject);

            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpPost]
        [Route("[action]")]
        public ActionResult<UserBaseAuthenticationResponse> Login(UserBaseAuthenticationRequest request)
        {
            try
            {
                var user = _authenticationService.Login(request.MobileNumber, request.Password);

                var response = ConvertModelService.ToDes<User, UserBaseAuthenticationResponse>(user);

                return Ok(response);

            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        //[HttpPost]
        //[Route("[action]")]
        //public ActionResult<UserBaseAuthenticationResponse> getUserFromToken(string token)
        //{
        //    try
        //    {
        //        var user = _jwtService.GetUserFromToken(token);
        //        return Ok(user);
        //    }
        //    catch (Exception ex)
        //    {
        //        return BadRequest(ex.Message);
        //    }
        //}
    }
}
