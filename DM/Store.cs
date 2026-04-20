using static Variables.Enums;

namespace DM
{
    public class Store : BaseDM
    {
        public required string Name { get; set; }
        public string? AboutUs { get; set; }
        public required StoreStatus Status { get; set; }
    }
}
