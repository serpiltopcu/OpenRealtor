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
    public class CoBuyer : BaseEntity
    {
        public long OfferId { get; set; }
        [ForeignKey("OfferId")]
        public Offer Offer { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string Email { get; set; }
        public string PhoneNumber { get; set; }
        public bool? IsSameAddressWithBuyer { get; set; }
        public string Address { get; set; }
        public string SignatureBase64 { get; set; }
        public DateTime? SignatureDate { get; set; }

        public static CoBuyerLog AddLog(CoBuyer arg) => new ()
        {
            IsActive = arg.IsActive,
            Address = arg.Address,
            CreatedByUserId = arg.CreatedByUserId,
            CreatedDate = arg.CreatedDate,
            DmlDate = arg.DmlDate,
            DmlType = arg.DmlType,
            DmlUserId = arg.DmlUserId,
            Email = arg.Email,
            PhoneNumber = arg.PhoneNumber,
            FirstName = arg.FirstName,
            LastName = arg.LastName,
            IsSameAddressWithBuyer = arg.IsSameAddressWithBuyer,
            LogDate = DateTime.UtcNow,
            OfferId = arg.OfferId,
            CoBuyerLId = arg.Id,
            SignatureBase64 = arg.SignatureBase64,
             SignatureDate = arg.SignatureDate
        };
    }
}
