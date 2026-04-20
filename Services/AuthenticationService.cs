using BM;
using DataAccess;
using DM;
using DM.Models;
using Microsoft.IdentityModel.Tokens;
using System;
using System.Collections.Generic;
using System.IdentityModel.Tokens.Jwt;
using System.Linq;
using System.Net.Http.Headers;
using System.Security.Claims;
using System.Text;
using System.Threading.Tasks;
using Variables;

namespace Services
{
    public class AuthenticationService
    {
        private readonly IRepository<User> _userRepository;
        private readonly JwtService _jwtService;

        public AuthenticationService(IRepository<User> userRepository, JwtService jwtService)
        {
            _userRepository = userRepository;
            _jwtService = jwtService;
        }

        public User Register(string MobileNumber, string Password)
        {
            var user = _userRepository.FirstOrDefault(u => u.MobileNumber == MobileNumber && u.IsVisible == true);
            if (user != null)
            {
                throw new InvalidOperationException("User already exists");
            }

            if (!MobileNumber.StartsWith("09") || !MobileNumber.All(char.IsNumber) || MobileNumber.Length != 11)
            {
                throw new ArgumentException("Enter a valid mobile number");
            }

            if (string.IsNullOrWhiteSpace(MobileNumber) || string.IsNullOrWhiteSpace(Password))
            {
                throw new ArgumentException("Please fill required fields");
            }

            var newUser = new User
            {
                MobileNumber = MobileNumber,
                Password = CryptoService.GetStringSha256Hash(Password),
                Token = null,
                EmailVerificationCode = null,
                MobileVerificationCode = null,
                TwoStepVerificationCode = null,
                ResetPassCode = null,
                Type = Enums.UserType.Regular,
                Status = Enums.UserStatus.Basic,
                Level = Enums.UserLevel.One
            };

            _userRepository.Insert(newUser);

            return newUser;
        }



        public User Login(string MobileNumber, string Password)
        {

            var validUser = _jwtService.IsValidUser(MobileNumber, Password);

            if (validUser == null)
            {
                throw new UnauthorizedAccessException("Invalid mobile number or password.");
            }
            else
            {
                validUser.Token = _jwtService.GenerateToken(validUser);
                validUser.DateLastLogIn = DateTime.Now;

                _userRepository.Update(validUser);

                return validUser;

            }
        }

    }
}
