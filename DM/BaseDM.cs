using System.ComponentModel.DataAnnotations;

namespace DM
{
    public class BaseDM
    {
        [Key]
        [ScaffoldColumn(false)]
        public Guid ID { get; set; }
        public bool IsVisible { get; set; }
        public DateTime DateCreate { get; set; }
        public DateTime? DateUpdate { get; set; }
    }
}