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
    public class PropertyFeatureLog : BaseLogEntity
    {
        public long PropertyId { get; set; }
        public string ParameterKey { get; set; }
        public string ParameterValue { get; set; }
    }
}
