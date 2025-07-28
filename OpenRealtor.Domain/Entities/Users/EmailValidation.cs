using OpenRealtor.Domain.Entities.Base;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OpenRealtor.Domain.Entities.Users
{
    public class EmailValidation:BaseEntityOnlyDml
    {
        public long? UserId { get; set; }
        [ForeignKey("UserId")]
        public User User { get; set; }
        public string Email { get; set; }
        public string Code { get; set; }
        public bool IsUsed { get; set; }
        public string TypeKey { get; set; }
        public DateTime ExpireDate  { get; set; }

    }
}
