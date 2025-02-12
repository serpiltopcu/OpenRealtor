using System.ComponentModel.DataAnnotations.Schema;
using OpenRealtor.Domain.Entities.Base;
using OpenRealtor.Domain.Entities.Property;

namespace OpenRealtor.Domain.Entities.Users
{
    public class BuyerGroup : BaseEntityOnlyDml
    {

        public long PropertyId { get; set; }
        [ForeignKey("PropertyId")]
        public Properties Property { get; set; }
        public long UserId { get; set; }
        [ForeignKey("UserId")]
        public User User { get; set; }
    }
}
