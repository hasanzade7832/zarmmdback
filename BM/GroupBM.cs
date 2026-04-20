using static Variables.Enums;

namespace BM
{
    public class AddGroupRequest
    {
        public required string Name { get; set; }
        public string? Description { get; set; }
        public required long DiffBuyPrice { get; set; }
        public required long DiffSellPrice { get; set; }
        public required string Code { get; set; }
    }


    public class EditGroupRequest
    {
        public Guid ID { get; set; }
        public string? Name { get; set; }
        public string? Description { get; set; }
        public long DiffBuyPrice { get; set; }
        public long DiffSellPrice { get; set; }
        public string? Code { get; set; }
    }


    public class DeleteGroupRequest
    {
        public required Guid ID { get; set; }
    }

    public class AddUserToGroupRequest
    {
        public required Guid UserID { get; set; }
        public required Guid ID { get; set; }
    }

    public class GroupInfo
    {
        public required string Name { get; set; }
        public string? Description { get; set; }
        public required long DiffBuyPrice { get; set; }
        public required long DiffSellPrice { get; set; }
        public required string Code { get; set; }
    }
}
