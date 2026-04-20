using static Variables.Enums;

namespace DM.Models
{
    public class Group : BaseDM
    {
        public required string Name { get; set; }
        public string? Description { get; set; }
        public required long DiffBuyPrice { get; set; }
        public required long DiffSellPrice { get; set; }
        public string Code { get; set; }
    }
}
