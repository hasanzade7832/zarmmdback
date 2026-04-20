using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Variables;

namespace DM.Models
{
    public class UserFinancial : BaseDM
    {
        public double TomanBalance { get; set; }

        public double BlockedTomanBalance { get; set; }

        [ForeignKey("UserID")]
        public Guid? UserID { get; set; }
        public  virtual User? User { get; set; }
    }
}