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
    public class GroupController : Controller
    {
        private readonly IRepository<User> _userRepository;

        private readonly GroupService _groupService;

        public GroupController(IRepository<User> userRepository, GroupService groupService)
        {
            _userRepository = userRepository;
            _groupService = groupService;
        }

        [Authorize]
        [HttpPost]
        [Route("[action]")]
        public ActionResult<Group> AddGroup(AddGroupRequest request)
        {
            try
            {
                var username = User?.Identity?.Name;
                var user = _userRepository.FirstOrDefault(u => u.MobileNumber == username && u.IsVisible == true);

                if (user!.Type != Enums.UserType.Admin)
                {
                    return BadRequest("Access denied");
                }

                var response = _groupService.AddGroup(request.Name, request.Description, request.DiffBuyPrice, request.DiffSellPrice, request.Code);
                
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
        public ActionResult<Group> EditGroup(EditGroupRequest request)
        {
            try
            {
                var username = User?.Identity?.Name;
                var user = _userRepository.FirstOrDefault(u => u.MobileNumber == username && u.IsVisible == true);

                if (user!.Type != Enums.UserType.Admin)
                {
                    return BadRequest("Access denied");
                }

                var editingGroup = _groupService.EditGroup(request);

                return Ok(editingGroup);

            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }


        [Authorize]
        [HttpGet]
        [Route("[action]")]
        public ActionResult<List<Group>> GroupsList()
        {
            try
            {
                var username = User?.Identity?.Name;
                var user = _userRepository.FirstOrDefault(u => u.MobileNumber == username && u.IsVisible == true);

                if (user!.Type != Enums.UserType.Admin)
                {
                    return BadRequest("Access denied");
                }


                var groupsList = _groupService.GroupsList();

                var responseGroupsList = new List<Group>();

                if (groupsList == null || groupsList.Count == 0)
                {
                    return responseGroupsList;
                }

                foreach (var group in groupsList)
                {
                    responseGroupsList.Add(group);
                }

                return Ok(responseGroupsList);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }


        [Authorize]
        [HttpPost]
        [Route("[action]")]
        public ActionResult<Group> DeleteGroup(DeleteGroupRequest request)
        {
            try
            {
                var username = User?.Identity?.Name;
                var user = _userRepository.FirstOrDefault(u => u.MobileNumber == username && u.IsVisible == true);

                if (user!.Type != Enums.UserType.Admin)
                {
                    return BadRequest("Access denied");
                }

                var deletedGroup = _groupService.DeleteGroup(request.ID);

                return Ok(deletedGroup);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }
    }
}