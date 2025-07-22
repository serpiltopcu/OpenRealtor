using OpenRealtor.Application.Common.Dto;
using OpenRealtor.Application.Methods.Command.Offer.UpdateOffer;
using Shared.Dto;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OpenRealtor.Application.Common.Interfaces
{
    public interface IOfferService
    {
        Task<DefaultResponse> UpdateOffer(Domain.Entities.Offers.Offer offer, UpsertOfferCommandModel request, CancellationToken cancellationToken, int? currentStep = null);
        Task<DefaultResponse> UpdateContingency(Domain.Entities.Offers.Offer offer, UpsertOfferCommandModel request, CancellationToken cancellationToken);
        Task<DefaultResponse> UpdateEscalationClause(Domain.Entities.Offers.Offer offer, UpsertOfferCommandModel request, CancellationToken cancellationToken);
        Task<DefaultResponse> UpdateBuyer(Domain.Entities.Offers.Offer offer, UpsertOfferCommandModel request, CancellationToken cancellationToken);
        Task<DefaultResponse> UpdateCoBuyer(Domain.Entities.Offers.Offer offer, UpsertOfferCommandModel request, CancellationToken cancellationToken);
        Task<DefaultResponse> AddDocuments(List<UpsertUserDocumentModel> docs, string type, long offerId, CancellationToken cancellationToken);
        Task DeleteDocuments(List<long> documentIds, long offerId, CancellationToken cancellationToken);
    }
}
