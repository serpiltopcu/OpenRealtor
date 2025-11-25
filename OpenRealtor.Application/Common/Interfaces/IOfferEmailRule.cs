using OpenRealtor.Application.Common.Dto.OfferMail;
using OpenRealtor.Domain.Entities.Offers;

namespace OpenRealtor.Application.Common.Interfaces
{
    public interface IOfferEmailRule
    {
        bool IsMatch(Offer offer, DateTime utcNow);
        EmailMessage BuildMessage(Offer offer);
    }
}
