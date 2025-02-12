using System.ComponentModel.DataAnnotations.Schema;
using OpenRealtor.Domain.Entities.Base;

namespace OpenRealtor.Domain.Entities.Users
{
    public class BuyerGroupMember : BaseEntityOnlyDml
    {

        public long BuyerGroupId { get; set; }
        [ForeignKey("BuyerGroupId")]
        public BuyerGroup BuyerGroup { get; set; }
        public string Name { get; set; }
        public string LastName { get; set; }
        public string Email { get; set; }
    }
}
