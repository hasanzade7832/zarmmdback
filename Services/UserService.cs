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
    public class UserService
    {
        private readonly IRepository<User> _userRepository;

        public UserService(IRepository<User> userRepository)
        {
            _userRepository = userRepository;
        }

        public List<User> GetAllUsers()
        {
            return _userRepository.Where(u => u.IsVisible == true);
        }

        public async Task<PagedResult<User>> GetPagedUsersAsync(int page, int pageSize, CancellationToken cancellationToken)
        {
            var query = _userRepository
                .Query()
                .Where(u => u.IsVisible == true);

            return await query.ToPagedResultAsync(page, pageSize, cancellationToken);
        }

        public List<User> GetAdminUseres()
        {
            return _userRepository.Where(u => u.IsVisible == true && u.Type == UserType.Admin);
        }

        public async Task<PagedResult<User>> GetPagedAdminUsersAsync(int page, int pageSize, CancellationToken cancellationToken)
        {
            var query = _userRepository
                .Query()
                .Where(u => u.IsVisible == true && u.Type == UserType.Admin);

            return await query.ToPagedResultAsync(page, pageSize, cancellationToken);
        }
    }
}
