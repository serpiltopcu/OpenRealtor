using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using OpenRealtor.Domain.Entities.Base;
using OpenRealtor.Domain.Entities.Logs.BaseLog;
using OpenRealtor.Domain.Entities.Offers;

namespace OpenRealtor.Domain.Entities.Logs.UserLogss
{
    public class UserLog : BaseLogEntity
    {
        public string Name { get; set; }
        public string LastName { get; set; }
        public string Email { get; set; }
        public string Password { get; set; }
        public string PhoneNumber { get; set; }
        public string RoleTypeKey { get; set; }
        public string StatusKey { get; set; }

    }
}
