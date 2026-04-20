using static Variables.Enums;

namespace BM
{
    public class AdminAddUserRequest
    {
        public required string MobileNumber { get; set; }
        public required string Password { get; set; }

        public UserType Type { get; set; }
        public UserStatus Status { get; set; }
        public UserLevel Level { get; set; }
        public Guid? GroupID { get; set; }


    }

    public class AdminEditUserRequest
    {
        public Guid ID { get; set; }
        public UserType? Type { get; set; }
        public UserStatus? Status { get; set; }
        public UserLevel? Level { get; set; }
        public Guid? GroupID { get; set; }
    }

    public class AdminUserResponse
    {
        public Guid ID { get; set; }
        public required string MobileNumber { get; set; }
        public UserType Type { get; set; }
        public UserStatus Status { get; set; }
        public UserLevel Level { get; set; }
        public Guid? GroupID { get; set; }
    }

    public class AdminGetListRequest
    {
        public Guid StockID { get; set; }
    }

    public class AdminGetPagedListRequest
    {
        public PageRequest PageRequest { get; set; } = new PageRequest();
        public Guid StockID { get; set; }
    }

    public class AdminDeleteUserRequest
    {
        public Guid UserID { get; set; }
    }

}
