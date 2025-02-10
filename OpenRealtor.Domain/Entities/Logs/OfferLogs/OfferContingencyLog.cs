using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using OpenRealtor.Domain.Entities.Base;
using OpenRealtor.Domain.Entities.Logs.BaseLog;
using OpenRealtor.Domain.Entities.Property;

namespace OpenRealtor.Domain.Entities.Logs.OfferLogs;
{
    public class OfferContingencyLog : BaseLogEntityOnlyDml
{
        public long OfferId { get; set; }
        public string ContingencyTypeKey { get; set; }
    }
}
