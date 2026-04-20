using DataAccess;
using DM.Models;
using Hubs;
using Microsoft.AspNetCore.SignalR;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Hubs
{
    public class HubsService<THub> where THub : Hub
    {
        private readonly IHubContext<THub> _hubContext;
        private readonly HubConnectionMapperService _connectionMappingService;
        private readonly IRepository<User> _userRepository;

        public HubsService(
            IHubContext<THub> hubContext,
            HubConnectionMapperService connectionMappingService,
            IRepository<User> userRepository)
        {
            _hubContext = hubContext;
            _connectionMappingService = connectionMappingService;
            _userRepository = userRepository;
        }

        public async Task SendToUser(Guid userID, string target, object arg1)
        {
            var userConnectionsList = _connectionMappingService.GetConnections(userID);

            if (userConnectionsList != null && userConnectionsList.Any())
            {
                foreach (string connectionID in userConnectionsList)
                {
                    await _hubContext.Clients.Client(connectionID).SendAsync(target, arg1);
                }
            }
        }

        public async Task SendToAllAdmins(string target, object arg1)
        {
            var adminUsers = _userRepository.Where(user => user.IsVisible && user.Type == Variables.Enums.UserType.Admin);

            foreach (var user in adminUsers)
            {
                var userConnectionsList = _connectionMappingService.GetConnections(user.ID);

                if (userConnectionsList != null && userConnectionsList.Any())
                {
                    foreach (string connectionID in userConnectionsList)
                    {
                        await _hubContext.Clients.Client(connectionID).SendAsync(target, arg1);
                    }
                }
            }
        }

        public async Task SendToAllRegularUsers(string target, object arg1)
        {
            var users = _userRepository.Where(user => user.IsVisible && 
            (user.Type == Variables.Enums.UserType.Regular || user.Type == Variables.Enums.UserType.Guest));

            foreach (var user in users)
            {
                var userConnectionsList = _connectionMappingService.GetConnections(user.ID);

                if (userConnectionsList != null && userConnectionsList.Any())
                {
                    foreach (string connectionID in userConnectionsList)
                    {
                        await _hubContext.Clients.Client(connectionID).SendAsync(target, arg1);
                    }
                }
            }
        }

        public async Task SendToAll(string target, object arg1)
        {
            await _hubContext.Clients.All.SendAsync(target, arg1);
        }
    }

}
