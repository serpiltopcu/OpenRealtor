using OpenRealtor.Domain.Entities.Base;
using OpenRealtor.Domain.Entities.Logs.BaseLog;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OpenRealtor.Domain.Entities.Logs.PropertyLogs;


public class PropertyLocationLog : BaseLogEntityOnlyDml
{
    public long PropertyId { get; set; }
    public decimal Lat { get; set; }
    public decimal Lng { get; set; }
    public string Country { get; set; }
    public string City { get; set; }
}
