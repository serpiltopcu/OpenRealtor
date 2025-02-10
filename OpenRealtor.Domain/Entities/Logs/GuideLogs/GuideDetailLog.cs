using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using OpenRealtor.Domain.Entities.Base;
using OpenRealtor.Domain.Entities.Logs.BaseLog;

namespace OpenRealtor.Domain.Entities.Logs.GuideLogs
{
    public class GuideDetailLog: BaseLogEntityOnlyDml
    {
        public long GuideId { get; set; }
        [ForeignKey("GuideId")]
        public GuideLog Guide { get; set; }
        public string Title { get; set; }
        public string Description { get; set; }
        public short Order { get; set; }
        public string Icon { get; set; }
    }
}
