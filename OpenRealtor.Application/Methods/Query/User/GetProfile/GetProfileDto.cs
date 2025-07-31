using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OpenRealtor.Application.Methods.Query.User.GetProfile
{
    public class GetProfileDto
    {
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string Name { get; set; }
        public string Email { get; set; }
        public string PhoneNumber { get; set; }
        public string Address { get; set; }
        public bool IsPhoneVerification { get; set; }
        public bool IsMailVerification { get; set; }
    }
}
