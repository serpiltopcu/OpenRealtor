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
    public class CoBuyerLog: BaseLogEntityOnlyLogDml
    {
        public long OfferId { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string Email { get; set; }
        public string PhoneNumber { get; set; }
        public bool IsSameAddressWithBuyer { get; set; }
        public string Address { get; set; }
        public bool IsActive { get; set; }

    }
}
