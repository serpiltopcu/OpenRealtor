using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OpenRealtor.Application.Methods.Query.Admin.User.GetUserList
{
    public class GetUserListDto
    {
        public long Id{ get; set; }
        public string Name{ get; set; }
        public string LastName { get; set; }
        public string Email{ get; set; }
        public string PhoneNumber{ get; set; }
        public bool IsMailVerification { get; set; }
        public bool IsPhoneVerification { get; set; }
        public string CreatedDate { get; set; }
        public bool IsActive { get; set; }
    }
}
