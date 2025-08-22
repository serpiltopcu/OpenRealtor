using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OpenRealtor.Application.Methods.Query.Documents.GetAllList
{
    public class GetAllListDto
    {
        public string Id { get; set; }
        public byte[] File{ get; set; }
        public string Type { get; set; }
        public string ContentType { get; set; }
        public string FileName { get; set; }
        public string Date { get; set; }
    }
}
