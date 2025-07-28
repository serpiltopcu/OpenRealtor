using OpenRealtor.Domain.Entities.Base;
using OpenRealtor.Domain.Entities.Logs.BaseLog;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OpenRealtor.Domain.Entities.Logs.OfferLogs
{
    public class BuyerLog : BaseLogEntity
    {
        public long BuyerId { get; set; }
        public long OfferId { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string Email { get; set; }
        public string PhoneNumber { get; set; }
        public string Address { get; set; }
        public string SignatureBase64 { get; set; }
        public DateTime? SignatureDate { get; set; }
    }
}
