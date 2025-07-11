using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using OpenRealtor.Domain.Entities.Logs.BaseLog;

namespace OpenRealtor.Domain.Entities.Logs.OfferLogs
{
 public   class EscalationClauseLog: BaseLogEntity
    {
        public long EscalationClauseId { get; set; }
        public long OfferId { get; set; }
        public decimal? MaximumOfferPrice { get; set; }
        public decimal? IncrementAmount { get; set; }
    }
}
