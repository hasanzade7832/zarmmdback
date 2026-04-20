using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace DM.Models
{
    public class UserProfile : BaseDM
    {
        public string? FirstName { get; set; }

        public string? LastName { get; set; }

        public string? Phone { get; set; }

        public string? PostalCode { get; set; }

        public string? City { get; set; }

        public string? Address { get; set; }

        public bool IsMale { get; set; }

        public DateTime? BirthDate { get; set; }

        public string? ProfileImgAddress { get; set; }


        [ForeignKey("UserID")]
        public Guid? UserID { get; set; }
        public  virtual User? User { get; set; }
    }
}
