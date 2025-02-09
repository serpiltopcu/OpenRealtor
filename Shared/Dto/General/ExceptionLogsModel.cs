using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Shared.Dto.General
{
    public class ExceptionLogsModel
    {
        public string RequestBody { get; set; }
        public string Path { get; set; }
        public string RequestHost { get; set; }
        public string ClientIp { get; set; }
        public DateTime CreateDate { get; set; }
        public string Headers { get; set; }
        public string UserId { get; set; }
        public string FacilityId { get; set; }
        public string ExceptionMessage { get; set; }
        public string StackTrace { get; set; }
        public string ExceptionObject { get; set; }
    }
}
