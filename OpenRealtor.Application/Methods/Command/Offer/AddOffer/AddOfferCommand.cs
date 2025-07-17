using MediatR;
using OpenRealtor.Application.Common.Dto;
using Shared.Dto;

namespace OpenRealtor.Application.Methods.Command.Offer.AddOffer
{
    public class AddOfferCommand : UpsertOfferCommandModel, IRequest<DefaultResponse<string>>
    {
        public string DraftOfferId { get; set; }
        public string ReferralSourceTypeKey { get; set; }
        public string ReferralOtherText { get; set; }
        public bool IsDraft { get; set; }
        public int CurrentStep { get; set; }
        public byte[] Attachment { get; set; }
    }
}
