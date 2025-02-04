using System.ComponentModel.DataAnnotations.Schema;
using OpenRealtor.Domain.Entities.Base;

namespace OpenRealtor.Domain.Entities.User
{
    public class OfferPreparationStatus: BaseEntityOnlyDml
    {
        public long UserId { get; set; }
        [ForeignKey("UserId")]
        public User User { get; set; }
        public bool HasPreApproval { get; set; }
        public bool HasInitialDeposit { get; set; }
        public bool HideOfferPage { get; set; }
    }
}
