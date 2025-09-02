using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Shared.Dto.General
{
    public class MailAttachmentInfoModel
    {
        public long Id { get; set; }
        public byte[] File { get; set; }
        public string Name { get; set; }
        public string TypeKey { get; set; }
        public string ContentTypeKey { get; set; }
    }
}
