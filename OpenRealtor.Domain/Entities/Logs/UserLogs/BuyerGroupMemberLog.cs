using OpenRealtor.Domain.Entities.Logs.BaseLog;

namespace OpenRealtor.Domain.Entities.Logs.UserLogss
{
    public class BuyerGroupMemberLog : BaseLogEntityOnlyDml
    {

        public long BuyerGroupId { get; set; }
        public string Name { get; set; }
        public string LastName { get; set; }
        public string Email { get; set; }
    }
}
