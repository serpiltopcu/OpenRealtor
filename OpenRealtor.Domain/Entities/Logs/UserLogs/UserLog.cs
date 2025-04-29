using OpenRealtor.Domain.Entities.Logs.BaseLog;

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
        public string Address { get; set; }
        public string StatusKey { get; set; }

    }
}
