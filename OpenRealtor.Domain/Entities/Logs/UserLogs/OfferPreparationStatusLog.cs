using System.ComponentModel.DataAnnotations.Schema;
using OpenRealtor.Domain.Entities.Base;
using OpenRealtor.Domain.Entities.Logs.BaseLog;

namespace OpenRealtor.Domain.Entities.Logs.UserLogss
{
    public class OfferPreparationStatusLog: BaseLogEntityOnlyDml
    {
        public long UserId { get; set; }
        public bool HasPreApproval { get; set; }
        public bool HasInitialDeposit { get; set; }
        public bool HideOfferPage { get; set; }
    }
}
