using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using OpenRealtor.Domain.Entities.Base;
using OpenRealtor.Domain.Entities.Property;
using OpenRealtor.Domain.Entities.Users;

namespace OpenRealtor.Domain.Entities.Offers;

public class Offer : BaseEntity
{
    public long PropertyId { get; set; }
    [ForeignKey("PropertyId")]
    public Properties Property { get; set; }
    public long UserId { get; set; }
    [ForeignKey("UserId")]
    public User User { get; set; }
    public decimal OfferAmount { get; set; }
    public decimal InitialDeposit { get; set; }
    public string StatusKey { get; set; }
    public DateTime? ClosingDate { get; set; }
    public DateTime? ExpirationDate { get; set; }
    public string DownPaymentTypeKey { get; set; }
    public string DownPayment { get; set; }


}
