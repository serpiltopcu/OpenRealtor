using System.ComponentModel.DataAnnotations.Schema;
using OpenRealtor.Domain.Entities.Base;
using OpenRealtor.Domain.Entities.Users;

namespace OpenRealtor.Domain.Entities.Offers
{
    public class OfferPreparationStatus : BaseEntityOnlyDml
    {
        public long? UserId { get; set; }
        [ForeignKey("UserId")]
        public User User { get; set; }
        public bool HasPreApproval { get; set; }
        public bool HasInitialDeposit { get; set; }
    }
}
