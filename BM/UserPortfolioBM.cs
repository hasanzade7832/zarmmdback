using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Variables;

namespace BM
{
    public class UserPortfolioInfo
    {
        public Guid? StockID { get; set; }

        public double Volume { get; set; }

        public double BlockedVolume { get; set; }
        public string StockName { get; set; }


    }

    public class AddVolumeAdmin
    {
        public Guid UserID { get; set; }
        public Guid StockID { get; set; }
        public double Volume { get; set; }
    }
}
