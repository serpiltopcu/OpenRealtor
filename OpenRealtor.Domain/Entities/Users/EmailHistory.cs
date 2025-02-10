using OpenRealtor.Domain.Entities.Base;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OpenRealtor.Domain.Entities.Users
{
    public class EmailHistory : BaseEntityOnlyDml
    {
       
        public string SenderEmail { get; set; } 
        public long UserId { get; set; }
        [ForeignKey("UserId")]
        public User User { get; set; }
        public string RecipientEmail { get; set; }
        public string Subject { get; set; }
        public string Body { get; set; }
        public string StatusKey { get; set; }
        public string ErrorMessage { get; set; }
        public DateTime SentDate { get; set; }
        public string AttachmentUrls { get; set; }
    }
}
