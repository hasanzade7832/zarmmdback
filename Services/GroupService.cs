using BM;
using DataAccess;
using DM.Models;


namespace Services
{
    public class GroupService
    {
        private readonly IRepository<DM.Models.Group> _groupRepository;
        private readonly IRepository<User> _userRepository;


        public GroupService(IRepository<DM.Models.Group> groupRepository, IRepository<User> userRepository)
        {
            _groupRepository = groupRepository;
            _userRepository = userRepository;
        }


        public List<DM.Models.Group> GroupsList()
        {
            var groupsList = _groupRepository.Where(group =>  group.IsVisible == true);

            return [.. groupsList];
        }


        public DM.Models.Group AddGroup(string Name, string? Description, long DiffBuyPrice, long DiffSellPrice, string Code)
        {

            var group = _groupRepository.FirstOrDefault(group => group.Code == Code && group.IsVisible == true);

            if (group != null)
            {
                throw new InvalidOperationException("This group already existed");
            }
           
            var newGroup = new DM.Models.Group
            {
                Name = Name,
                Description = Description,
                DiffBuyPrice = DiffBuyPrice,
                DiffSellPrice = DiffSellPrice,
                Code = Code
            };

            _groupRepository.Insert(newGroup);

            return newGroup;
        }

        public DM.Models.Group EditGroup(EditGroupRequest request)
        {
            var exsitedGroup = _groupRepository.FirstOrDefault(group => group.ID == request.ID && group.IsVisible == true);

            if (exsitedGroup == null)
            {
                throw new InvalidOperationException("Group not found");
            }

            exsitedGroup.Name = request.Name ?? exsitedGroup.Name;
            exsitedGroup.Description = request.Description ?? exsitedGroup.Description;
            exsitedGroup.DiffBuyPrice = request?.DiffBuyPrice ?? exsitedGroup.DiffBuyPrice;
            exsitedGroup.DiffSellPrice = request?.DiffSellPrice ?? exsitedGroup.DiffSellPrice;
            exsitedGroup.Code = request.Code ?? exsitedGroup.Code;

            _groupRepository.Update(exsitedGroup);

            return exsitedGroup;
        }

        public DM.Models.Group DeleteGroup(Guid groupID)
        {
            var group = _groupRepository.FirstOrDefault(group => group.ID == groupID && group.IsVisible == true);

            if (group == null)
            {
                throw new InvalidOperationException("Group not found");
            }

            var deletedGroup = _groupRepository.Delete(group);

            return deletedGroup;
        }


        public Group? GetUserGroup(Guid userID)
        {
            var user = _userRepository.FirstOrDefault(user => user.ID == userID && user.IsVisible == true);

            if (user == null)
            {
                throw new InvalidOperationException("user not found");
            }

            var group = _groupRepository.FirstOrDefault(group => group.ID == user.GroupID && group.IsVisible == true);

            return group;
        }

    }
}
