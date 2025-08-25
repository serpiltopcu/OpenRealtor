using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OpenRealtor.Application.Common.Dto
{
    public class SendMailQueryModel
    {
        public string EmailType { get; set; }
        public string OfferId { get; set; }
        public byte[] Pdf{ get; set; }
        public string AttachmentName { get; set; }
        public DateTime Date { get; set; }
        public string Address { get; set; }
        public SendMailInfoQueryModel Buyer { get; set; }
        public SendMailInfoQueryModel CoBuyer { get; set; }

    }
    public class SendMailInfoQueryModel
    {
        public string Name { get; set; }
        public string Email { get; set; }

    }

}
