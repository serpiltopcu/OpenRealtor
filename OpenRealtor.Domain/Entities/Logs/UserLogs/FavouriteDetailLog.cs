using OpenRealtor.Domain.Entities.Logs.BaseLog;

namespace OpenRealtor.Domain.Entities.Logs.UserLogss;

public class FavouriteDetailLog : BaseLogEntity
{
    public long FavouriteId { get; set; }
    public long PropertyId { get; set; }
    public bool IsActive { get; set; }
}
