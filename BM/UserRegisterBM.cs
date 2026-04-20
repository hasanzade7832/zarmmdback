using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using static Variables.Enums;

namespace BM
{
    public class UserBaseAuthenticationRequest
    {
        public required string MobileNumber { get; set; }
        public required string Password { get; set; }
    }

    public class UserBaseAuthenticationResponse
    {
        public Guid ID { get; set; }
        public string? MobileNumber { get; set; }
        public string? Token { get; set; }
        public UserType Type { get; set; }
    }
}
