using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OpenRealtor.Application.Methods.Query.TaskTimeline.GetList
{
    public class GetListDto
    {
        public string Address { get; set; }
        public string OfferId { get; set; }
        public List<GetListInfoDto> List{ get; set; } = new List<GetListInfoDto>();
    }
    public class GetListInfoDto 
    {
        public string Id { get; set; }
        public string TypeKey { get; set; }
        public string StatusKey { get; set; }
        public DateTime DueDate { get; set; }
        public DateTime ActionDate { get; set; }
        public string OfDays { get; set; }
        public int Order { get; set; }
    }
}
