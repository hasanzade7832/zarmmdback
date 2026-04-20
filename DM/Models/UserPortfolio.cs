using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace DM.Models
{
    public class UserPortfolio : BaseDM
    {
        [ForeignKey("StockID")]
        public Guid? StockID { get; set; }
        public  virtual Stock? Stock { get; set; }

        public double Volume { get; set; }
        public double BlockedVolume { get; set; }

        [ForeignKey("UserID")]
        public Guid? UserID { get; set; }
        public  virtual User? User { get; set; }
    }
}