using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Shared.Dto.General
{
    public class StreamRequestModel
    {
        public object Data { get; set; }
        public string SubUrl { get; set; }
        public string Url { get; set; }
        public string PatientId { get; set; }
        public string VisitNumber { get; set; }
    }
}
