using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using OpenRealtor.Domain.Entities.Base;
using OpenRealtor.Domain.Entities.Logs.BaseLog;
using OpenRealtor.Domain.Entities.Property;

namespace OpenRealtor.Domain.Logs.UserLogs
{
    public class BuyerGroupLog : BaseLogEntityOnlyDml
    {

        public long PropertyId { get; set; }
        public long UserId { get; set; }
    }
}
