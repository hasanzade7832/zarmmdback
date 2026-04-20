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
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using Variables;
using static Variables.Enums;

namespace Services
{
    public class AdminService
    {
        private readonly IRepository<User> _userRepository;
        private readonly IRepository<DM.Models.Group> _groupRepository;


        public AdminService(IRepository<User> userRepository, IRepository<DM.Models.Group> groupRepository)
        {
            _userRepository = userRepository;
            _groupRepository = groupRepository;
        }

        public User AddUser(AdminAddUserRequest addingUser)
        {
            var user = _userRepository.FirstOrDefault(u => u.MobileNumber == addingUser.MobileNumber && u.IsVisible == true);
            if (user != null)
            {
                throw new InvalidOperationException("User already exists");
            }

            if (!addingUser.MobileNumber!.StartsWith("09") || !addingUser.MobileNumber.All(char.IsNumber) 
                || addingUser.MobileNumber.Length != 11)
            {
                throw new ArgumentException("Enter a valid mobile number");
            }

            if (string.IsNullOrWhiteSpace(addingUser.MobileNumber) || string.IsNullOrWhiteSpace(addingUser.Password) 
                || !Enum.IsDefined(typeof(UserType), addingUser.Type) || !Enum.IsDefined(typeof(UserStatus), addingUser.Status) 
                || !Enum.IsDefined(typeof(UserLevel), addingUser.Level))
            {
                
                throw new ArgumentException("Please fill required fields");
            }

            var group = _groupRepository.FirstOrDefault(group => group.ID == addingUser.GroupID && group.IsVisible == true);


            var newUser = new User
            {
                MobileNumber = addingUser.MobileNumber,
                Password = CryptoService.GetStringSha256Hash(addingUser.Password),
                Token = null,
                EmailVerificationCode = null,
                MobileVerificationCode = null,
                TwoStepVerificationCode = null,
                ResetPassCode = null,
                Type = addingUser.Type,
                Status = addingUser.Status,
                Level = addingUser.Level,
                GroupID = group?.ID,
            };

            _userRepository.Insert(newUser);


            return newUser;
        }


        public User EditUser(AdminEditUserRequest editUser)
        {
            var user = _userRepository.FirstOrDefault(u => u.ID == editUser.ID && u.IsVisible == true);
            if (user == null)
            {
                throw new InvalidOperationException("User not found");
            }

            user.Type = editUser.Type ?? user.Type;
            user.Status = editUser.Status ?? user.Status;
            user.Level = editUser.Level ?? user.Level;
            user.GroupID = editUser.GroupID;
            
            _userRepository.Update(user);

            return user;
        }

        public User DeleteUser(AdminDeleteUserRequest request)
        {
            var user = _userRepository.FirstOrDefault(u => u.ID == request.UserID && u.IsVisible == true);
            if (user == null)
            {
                throw new InvalidOperationException("User not found");
            }

            _userRepository.Delete(user);

            return user;
        }


    }
}
