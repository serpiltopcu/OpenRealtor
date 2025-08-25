using OpenRealtor.Application.Common.Dto;
using OpenRealtor.Application.Methods.Command.Offer.AddOffer;
using OpenRealtor.Application.Methods.Command.Offer.UpdateOffer;
using OpenRealtor.Domain.Entities.Offers;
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
        Task DeleteDocuments(List<string> documentIds, long offerId, CancellationToken cancellationToken);
        List<long> GetNewDocumentIds(List<long> totalDocumentIds, string type, Offer offer);
        Task AddDocuments(List<string> docIds, string type, long offerId, CancellationToken cancellationToken);
        Task AddPdfMail(SendMailQueryModel data, CancellationToken cancellationToken);
        Task<DefaultResponse> UpdateDocument(Offer offer, UpsertOfferCommandModel request, CancellationToken cancellationToken);

        Task UpdatePdfAttachment(byte[] pdf, long offerId, string type, string attachmentName, CancellationToken cancellationToken);
        Task<Domain.Entities.Offers.Offer> AddContingency(AddOfferCommand request, Domain.Entities.Offers.Offer dto, CancellationToken cancellationToken);
        string GetStatus(string key);
        string CreateAttachmentName(string firstName, string lastName, string address);
        Task<DefaultResponse> UpdateUserInfo(dynamic info, CancellationToken ct);

    }
}
