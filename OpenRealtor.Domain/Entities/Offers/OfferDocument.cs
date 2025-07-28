using OpenRealtor.Domain.Entities.Base;
using OpenRealtor.Domain.Entities.Logs.OfferLogs;
using OpenRealtor.Domain.Entities.Logs.UserLogss;
using OpenRealtor.Domain.Entities.Users;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OpenRealtor.Domain.Entities.Offers
{
    public class OfferDocument : BaseEntity
    {
        public long OfferId { get; set; }
        [ForeignKey("OfferId")]
        public Offer Offer { get; set; }
        public long UserDocumentId { get; set; }
        [ForeignKey("UserDocumentId")]
        public UserDocument Document { get; set; }
        public string TypeKey { get; set; }

        public static OfferDocumentLog AddLog(OfferDocument arg) => new OfferDocumentLog()
        {
            CreatedByUserId = arg.CreatedByUserId,
            CreatedDate = arg.CreatedDate,
            DmlDate = arg.DmlDate,
            DmlType = arg.DmlType,
            DmlUserId = arg.DmlUserId,
            IsActive = arg.IsActive,
            LogDate = DateTime.UtcNow,
            TypeKey = arg.TypeKey,
            UserDocumentId = arg.UserDocumentId,
            OfferId = arg.OfferId,
            OfferDocumentId = arg.Id
        };

        public static IEnumerable<OfferDocumentLog> AddLog(IEnumerable<OfferDocument> args) => args.Select(arg => AddLog(arg));
    }
}
