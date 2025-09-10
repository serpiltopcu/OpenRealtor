using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OpenRealtor.Application.Methods.Query.Admin.Feedback
{
    public class GetFeedBackDto
    {
        public long Id { get; set; }
        public long UserId { get; set; }
        public string Name { get; set; }
        public int  Rate { get; set; }
        public string Message { get; set; }
        public DateTime CreatedDate { get; set; }
    }
}
