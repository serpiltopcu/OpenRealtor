using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using OpenRealtor.Domain.Entities.Base;
using OpenRealtor.Domain.Entities.Property;
using OpenRealtor.Domain.Entities.Users;

namespace OpenRealtor.Domain.Entities.Messages
{
    public class MessageDetail
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public long Id { get; set; }
        public long MessageId { get; set; }
        [ForeignKey("MessageId")]
        public Message Message { get; set; }
        public long FromUserId { get; set; }
        [ForeignKey("FromUserId")]
        public User FromUser { get; set; }
        public long ToUserId { get; set; }
        [ForeignKey("ToUserId")]
        public User ToUser { get; set; }
        public string Text { get; set; }
        public string StatusKey { get; set; }
        public DateTime CreatedDate { get; set; }
        public DateTime? DmlDate { get; set; }
    }
}
