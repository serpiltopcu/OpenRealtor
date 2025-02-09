using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using OpenRealtor.Domain.Entities.Base;

namespace OpenRealtor.Domain.Entities.Users
{
    public class BuyerGroupMember : BaseEntityOnlyDml
    {

        public long BuyerGroupId { get; set; }
        [ForeignKey("BuyerGroupId")]
        public BuyerGroup BuyerGroup { get; set; }
        public long UserId { get; set; }
        [ForeignKey("UserId")]
        public User User { get; set; }
    }
}
