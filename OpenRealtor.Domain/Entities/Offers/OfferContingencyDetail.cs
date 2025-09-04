using OpenRealtor.Domain.Entities.Base;
using OpenRealtor.Domain.Entities.Logs.OfferLogs;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Diagnostics;

namespace OpenRealtor.Domain.Entities.Offers
{
    public class OfferContingencyDetail : BaseEntity
    {
        public long OfferContingencyId { get; set; }
        [ForeignKey(" OfferContingencyId")]
        public OfferContingency OfferContingency { get; set; }
        public string ParameterTypeKey { get; set; }
        public DateTime? ActionDate { get; set; }
        public string ParameterValue { get; set; }
        public string StatusKey { get; set; }
        public int Order { get; set; }

        public static OfferContingencyDetailLog AddLog(OfferContingencyDetail arg) => new()
        {
            StatusKey = arg.StatusKey,
            ParameterValue = arg.ParameterValue,
            CreatedByUserId = arg.CreatedByUserId,
            CreatedDate = arg.CreatedDate,
            DmlDate = arg.DmlDate,
            DmlType = arg.DmlType,
            DmlUserId = arg.DmlUserId,
            IsActive = arg.IsActive,
            LogDate = DateTime.UtcNow,
            OfferContingencyDetailId = arg.Id,
            ParameterTypeKey = arg.ParameterTypeKey,
            ActionDate = arg.ActionDate
        };

        public static IEnumerable<OfferContingencyDetailLog> AddLog(IEnumerable<OfferContingencyDetail> args) => args.Select(arg => AddLog(arg));
    }
}
