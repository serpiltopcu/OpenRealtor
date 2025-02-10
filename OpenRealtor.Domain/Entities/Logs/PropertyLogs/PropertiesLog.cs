using OpenRealtor.Domain.Entities.Base;
using OpenRealtor.Domain.Entities.Logs.BaseLog;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OpenRealtor.Domain.Entities.Logs.PropertyLogs
{
    public class PropertiesLog : BaseLogEntity
    {
        public string Title { get; set; }
        public string Description { get; set; }
        public decimal Price { get; set; }
        public string StatusKey { get; set; }
        public string TypeKey { get; set; }
        public string ListingStatusKey { get; set; }
        public string ListingTypeKey { get; set; }
        public long? AgentId { get; set; }
    }
}
