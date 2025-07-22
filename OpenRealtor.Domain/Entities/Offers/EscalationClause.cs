using OpenRealtor.Domain.Entities.Base;
using OpenRealtor.Domain.Entities.Logs.OfferLogs;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OpenRealtor.Domain.Entities.Offers
{
    public class EscalationClause : BaseEntity
    {
        public long OfferId { get; set; }
        [ForeignKey("OfferId")]
        public Offer Offer { get; set; }
        public decimal? MaximumOfferPrice { get; set; }
        public decimal? IncrementAmount { get; set; }

        public static EscalationClauseLog AddLog(EscalationClause arg) => new()
        {
            IsActive = arg.IsActive,
            CreatedByUserId = arg.CreatedByUserId,
            CreatedDate = arg.CreatedDate,
            DmlDate = arg.DmlDate,
            DmlType = arg.DmlType,
            DmlUserId = arg.DmlUserId,
            LogDate = DateTime.UtcNow,
            OfferId = arg.OfferId,
            IncrementAmount = arg.IncrementAmount,
            MaximumOfferPrice = arg.MaximumOfferPrice
        };

        public static IEnumerable<EscalationClauseLog> AddLog(IEnumerable<EscalationClause> args) => args.Select(arg => AddLog(arg));
    }
}
