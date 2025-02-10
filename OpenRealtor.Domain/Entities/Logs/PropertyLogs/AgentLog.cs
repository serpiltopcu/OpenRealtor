using OpenRealtor.Domain.Entities.Base;
using OpenRealtor.Domain.Entities.Logs.BaseLog;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OpenRealtor.Domain.Entities.Logs.PropertyLogs
{
    public class AgentLog: BaseLogEntity
    {
        public string Name { get; set; }
        public string Phone { get; set; }
        public string Email { get; set; }
        public string OfficeName { get; set; }
        public string MlsId { get; set; }
    }
}
