using OpenRealtor.Domain.Entities.Base;
using OpenRealtor.Domain.Entities.Logs.OfferLogs;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Diagnostics;

namespace OpenRealtor.Domain.Entities.Offers
{
    public class OfferContingency : BaseEntity
    {
        public long OfferId { get; set; }
        [ForeignKey("OfferId")]
        public Offer Offer { get; set; }
        public string TypeKey { get; set; }
        public bool IsSelect { get; set; }
        public OfferContingency()
        {
            OfferContingencyDetails = new HashSet<OfferContingencyDetail>();
        }

        public ICollection<OfferContingencyDetail> OfferContingencyDetails { get; set; }

        public static OfferContingencyLog AddLog(OfferContingency arg) => new()
        {
            CreatedByUserId = arg.CreatedByUserId,
            CreatedDate = arg.CreatedDate,
            DmlDate = arg.DmlDate,
            DmlType = arg.DmlType,
            DmlUserId = arg.DmlUserId,
            IsActive = arg.IsActive,
            IsSelect = arg.IsSelect,
            LogDate = DateTime.UtcNow,
            OfferId = arg.OfferId,
            TypeKey = arg.TypeKey,
            OfferContingencyId = arg.Id
        };

        public static IEnumerable<OfferContingencyLog> AddLog(IEnumerable<OfferContingency> args) => args.Select(arg => AddLog(arg));
    }
}
