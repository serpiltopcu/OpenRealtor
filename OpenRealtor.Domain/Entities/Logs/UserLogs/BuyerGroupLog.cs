using OpenRealtor.Domain.Entities.Logs.BaseLog;

namespace OpenRealtor.Domain.Logs.UserLogs
{
    public class BuyerGroupLog : BaseLogEntityOnlyDml
    {

        public long PropertyId { get; set; }
        public long UserId { get; set; }
    }
}
