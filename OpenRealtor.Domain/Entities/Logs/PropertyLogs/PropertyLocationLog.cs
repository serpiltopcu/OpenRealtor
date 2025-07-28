using OpenRealtor.Domain.Entities.Logs.BaseLog;

namespace OpenRealtor.Domain.Entities.Logs.PropertyLogs;


public class PropertyLocationLog : BaseLogEntityOnlyDml
{
    public long PropertyId { get; set; }
    public decimal Lat { get; set; }
    public decimal Lng { get; set; }
    public string Country { get; set; }
    public string City { get; set; }
}
