using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using static Variables.Enums;

namespace DM.Models
{
    public class User : BaseDM
    {
        public required string MobileNumber { get; set; }

        public required string Password { get; set; }

        public string? Token { get; set; }

        public string? EmailVerificationCode { get; set; }
        public string? MobileVerificationCode { get; set; }
        public string? TwoStepVerificationCode { get; set; }

        public string? ResetPassCode { get; set; }

        public DateTime? DateLastLogIn { get; set; }

        public UserType Type { get; set; }
        public UserStatus Status { get; set; }
        public UserLevel Level { get; set; }

        public ICollection<UserCard>? UserCards { get; set; }

        [ForeignKey("GroupID")]
        public Guid? GroupID { get; set; }
        public virtual Group? Group { get; set; }
    }
}
