using OpenRealtor.Domain.Entities.Base;
using OpenRealtor.Domain.Entities.Logs.OfferLogs;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OpenRealtor.Domain.Entities.Offers
{
    public class Buyer : BaseEntity
    {
        public long OfferId { get; set; }
        [ForeignKey("OfferId")]
        public Offer Offer { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string Email { get; set; }
        public string PhoneNumber { get; set; }
        public string Address { get; set; }
        public string SignatureBase64 { get; set; }
        public DateTime? SignatureDate { get; set; }

        public static BuyerLog AddLog(Buyer arg) => new()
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
            LogDate = DateTime.UtcNow,
            OfferId = arg.OfferId,
            BuyerId = arg.Id,
            SignatureBase64 = arg.SignatureBase64,
            SignatureDate = arg.SignatureDate
        };
    }
}
