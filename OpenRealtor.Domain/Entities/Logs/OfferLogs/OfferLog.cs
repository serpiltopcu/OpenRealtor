using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using OpenRealtor.Domain.Entities.Base;
using OpenRealtor.Domain.Entities.Logs.BaseLog;
using OpenRealtor.Domain.Entities.Property;
using OpenRealtor.Domain.Entities.Users;

namespace OpenRealtor.Domain.Entities.Logs.OfferLogs;

public class OfferLog : BaseLogEntity
{
    public long PropertyId { get; set; }
    public long UserId { get; set; }
    public decimal OfferAmount { get; set; }
    public decimal InitialDeposit { get; set; }
    public string StatusKey { get; set; }
    public DateTime? ClosingDate { get; set; }
    public DateTime? ExpirationDate { get; set; }
    public string DownPaymentTypeKey { get; set; }
    public string DownPayment { get; set; }


}
