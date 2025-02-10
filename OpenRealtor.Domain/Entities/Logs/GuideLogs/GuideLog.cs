using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using OpenRealtor.Domain.Entities.Base;
using OpenRealtor.Domain.Entities.Logs.BaseLog;

namespace OpenRealtor.Domain.Entities.Logs.GuideLogs;

public class GuideLog : BaseLogEntityOnlyDml
{
    public string Title { get; set; }
    public string Description { get; set; }
    public short Order { get; set; }

}
