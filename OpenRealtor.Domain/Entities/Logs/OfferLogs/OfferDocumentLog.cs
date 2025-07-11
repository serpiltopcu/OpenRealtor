using OpenRealtor.Domain.Entities.Logs.BaseLog;
using OpenRealtor.Domain.Entities.Users;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OpenRealtor.Domain.Entities.Logs.OfferLogs
{
  public  class OfferDocumentLog: BaseLogEntity
    {
        public long OfferDocumentId { get; set; }
        public long OfferId { get; set; }
        public long UserDocumentId { get; set; }
        public string TypeKey { get; set; }
    }
}
