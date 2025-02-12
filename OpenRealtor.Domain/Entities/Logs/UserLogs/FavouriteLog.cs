using OpenRealtor.Domain.Entities.Logs.BaseLog;

namespace OpenRealtor.Domain.Entities.Logs.UserLogss
{
    public class FavouriteLog : BaseLogEntity
    {
        public long UserId { get; set; }
        public string Title { get; set; }
        public bool IsActive { get; set; }
    }
}
