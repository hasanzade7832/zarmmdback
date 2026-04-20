using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Microsoft.EntityFrameworkCore;
using DM;
using BM;
using DM.Models;
using Microsoft.Extensions.Configuration;
using DataAccess;
using static Variables.Enums;

namespace Services
{
    public class JwtService(IConfiguration configuration, IRepository<User> userRepository)
    {
        private readonly JwtSettings _jwtSettings = configuration.GetSection("Jwt").Get<JwtSettings>()
            ?? throw new FileNotFoundException("jwt settings not found. Please add it to appsettings.json file.");

        public string GenerateToken(User user)
        {
            var claims = new List<Claim>
            {
                new Claim(ClaimTypes.NameIdentifier, user.ID.ToString()),

                new Claim(ClaimTypes.Name, user.MobileNumber),

                // Add additional claims as needed (e.g., roles)

            };

            if (user.Type == UserType.Admin)
            {
                claims.Add(new Claim(ClaimTypes.Role, "Admin"));
            }

            var securityKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_jwtSettings.Secret));

            var credentials = new SigningCredentials(securityKey, SecurityAlgorithms.HmacSha256);

            var tokenDescriptor = new SecurityTokenDescriptor
            {
                Subject = new ClaimsIdentity(claims),

                Expires = DateTime.UtcNow.AddMinutes(_jwtSettings.TokenExpiryInMinutes),

                SigningCredentials = credentials,

                Issuer = _jwtSettings.Issuer,

                Audience = _jwtSettings.Audience
            };

            var tokenHandler = new JwtSecurityTokenHandler();

            var securityToken = tokenHandler.CreateToken(tokenDescriptor);

            return tokenHandler.WriteToken(securityToken);

        }

        public User IsValidUser(string MobileNumber, string Password)
        {
            var existedUser = userRepository.FirstOrDefault(u => u.MobileNumber == MobileNumber && u.Status != UserStatus.Inactive && u.IsVisible);


            if (existedUser != null)
            {
                if (existedUser.Password == CryptoService.GetStringSha256Hash(Password))
                {
                    return existedUser;
                }
                else
                {
                    throw new Exception("Password is not correct");
                }
            }
            else
            {
                throw new Exception("User not found");
            }
        }

        public static bool IsPasswordRight(string password, User user)
        {
            var HashPass = CryptoService.GetStringSha512Hash(password);

            if (HashPass == user.Password)
            {
                return true;
            }
            return false;
        }

        public User? GetUserFromToken(string token)
        {
            var tokenHandler = new JwtSecurityTokenHandler();
            var validationParameters = new TokenValidationParameters
            {
                ValidateIssuer = true,
                ValidateAudience = true,
                ValidateIssuerSigningKey = true,
                ValidIssuer = _jwtSettings.Issuer,
                ValidAudience = _jwtSettings.Audience,
                IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_jwtSettings.Secret)),
                ValidateLifetime = true, // optional; set to false if you want to handle expired tokens differently
                ClockSkew = TimeSpan.Zero // reduce the clock skew if needed
            };

            try
            {
                // Validate the token and get the principal
                var principal = tokenHandler.ValidateToken(token, validationParameters, out SecurityToken validatedToken);

                // Ensure the token is a valid JWT token
                if (validatedToken is JwtSecurityToken jwtToken && jwtToken.Header.Alg.Equals(SecurityAlgorithms.HmacSha256, StringComparison.InvariantCultureIgnoreCase))
                {
                    // Extract user ID from the claims
                    var userIdClaim = principal.FindFirst(ClaimTypes.NameIdentifier);
                    if (userIdClaim != null)
                    {
                        // Use the user repository to retrieve the user from the database
                        var userId = userIdClaim.Value;
                        return userRepository.FirstOrDefault(u => u.ID.ToString() == userId);
                    }
                }

                throw new SecurityTokenException("Invalid token");
            }
            catch (Exception)
            {
                throw new SecurityTokenException("Invalid token");
            }
        }
    }
}
