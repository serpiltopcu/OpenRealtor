using OpenRealtor.Domain.Entities.Base;
using OpenRealtor.Domain.Entities.Users;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OpenRealtor.Domain.Entities.Offers
{
    public class Draft:BaseEntityOnlyDml
    {
        public long? UserId { get; set; }
        [ForeignKey("UserId")]
        public User User { get; set; }
        public int CurrentStep { get; set; }
        public string JsonData { get; set; }
    }
}
