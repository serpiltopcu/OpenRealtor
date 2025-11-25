using OpenRealtor.Application.Common.Dto.OfferMail;
using OpenRealtor.Application.Common.Dto.OfferMail.Templates;
using OpenRealtor.Application.Common.Interfaces;
using OpenRealtor.Domain.Entities.Offers;
using Shared.Dto.OfferModel;
using Shared.Helper;

namespace OpenRealtor.Application.Common.Services.OfferEmail
{
    public abstract class OfferEmailRuleBase( ) : IOfferEmailRule
    {
        private static readonly OfferEmailContextBuilder offerEmailContextBuilder = new();
        protected abstract string TemplateKey { get; }
        protected abstract int OffsetDays { get; }
        protected abstract OfferEventType TriggerType { get; }
        protected abstract OfferDeadlineType? DeadlineType { get; }

        public EmailMessage BuildMessage(Offer offer)
        {
            var ctx = offerEmailContextBuilder.Build(offer);

            var (subject, body) = OfferEmailTemplates.Render(TemplateKey, ctx);

            var uniqueKey = $"{offer.Id}:{TemplateKey}:{offer.AcceptedDate:yyyyMMdd}:{ctx.InspectionDeadline:yyyyMMdd}";

            return new EmailMessage(offer.Buyer.Email, subject, body, uniqueKey);
        }
        protected virtual bool ShouldRunForOffer(Offer offer) => true;
        public bool IsMatch(Offer offer, DateTime utcNow)
        {
            if (!ShouldRunForOffer(offer))
                return false;

            if (offer.AcceptedDate is null)
                return false;

            DateTime scheduledDate;

            switch (TriggerType)
            {
                case OfferEventType.AfterAcceptance:
                    {
                        // acceptance + offsetDays
                        scheduledDate = offer.AcceptedDate.Value.Date.AddDays(OffsetDays);
                        break;
                    }

                case OfferEventType.BeforeDeadline:
                    {
                        if (DeadlineType is null)
                            return false;

                        var deadline = GetDeadline(offer, DeadlineType.Value);
                        if (deadline is null)
                            return false;

                        // deadline - offsetDays
                        scheduledDate = deadline.Value.Date.AddDays(-OffsetDays);
                        break;
                    }

                case OfferEventType.BeforeClosing:
                    {
                        if (offer.DmlDate is null)
                            return false;

                        scheduledDate = offer.DmlDate.Value.Date.AddDays(-OffsetDays);
                        break;
                    }

                default:
                    return false;
            }

            // Gün bazlı trigger: bugün mü?
            return scheduledDate.Date == utcNow.Date;
        }

        private DateTime? GetDeadline(Offer offer, OfferDeadlineType type) => type switch
        {
            OfferDeadlineType.InspectionDeadline =>
                GetInspectionData(offer, ContingencyTypeKeyModel.Inspection)
                    .FirstOrDefault(a => a.ParameterTypeKey == OfferContingencyParameterTypeKeyModel.ToDate)
                    ?.ParameterValue.ConvertStringToDatetime(),

            OfferDeadlineType.PestInspectionDeadline =>
                GetInspectionData(offer, ContingencyTypeKeyModel.PEST)
                    .FirstOrDefault(a => a.ParameterTypeKey == OfferContingencyParameterTypeKeyModel.ToDate)
                    ?.ParameterValue.ConvertStringToDatetime(),

            OfferDeadlineType.RadonTestDeadline =>
                GetInspectionData(offer, ContingencyTypeKeyModel.Radon)
                    .FirstOrDefault(a => a.ParameterTypeKey == OfferContingencyParameterTypeKeyModel.ToDate)
                    ?.ParameterValue.ConvertStringToDatetime(),

            OfferDeadlineType.InspectionContingencyDeadline =>
                GetInspectionData(offer, ContingencyTypeKeyModel.Inspection)
                    .FirstOrDefault(a => a.ParameterTypeKey == OfferContingencyParameterTypeKeyModel.ToDate)
                    ?.ParameterValue.ConvertStringToDatetime(),

            OfferDeadlineType.PestContingencyDeadline =>
                GetInspectionData(offer, ContingencyTypeKeyModel.PEST)
                    .FirstOrDefault(a => a.ParameterTypeKey == OfferContingencyParameterTypeKeyModel.ToDate)
                    ?.ParameterValue.ConvertStringToDatetime(),

            OfferDeadlineType.RadonContingencyDeadline =>
                GetInspectionData(offer, ContingencyTypeKeyModel.Radon)
                    .FirstOrDefault(a => a.ParameterTypeKey == OfferContingencyParameterTypeKeyModel.ToDate)
                    ?.ParameterValue.ConvertStringToDatetime(),

            OfferDeadlineType.LoanApplicationDeadline =>
                GetInspectionData(offer, ContingencyTypeKeyModel.Mortgage)
                    .FirstOrDefault(a => a.ParameterTypeKey == OfferContingencyParameterTypeKeyModel.ToDate)
                    ?.ParameterValue.ConvertStringToDatetime(),

            OfferDeadlineType.LoanCommitmentDeadline =>
                GetInspectionData(offer, ContingencyTypeKeyModel.Mortgage)
                    .FirstOrDefault(a => a.ParameterTypeKey == OfferContingencyParameterTypeKeyModel.ToDate)
                    ?.ParameterValue.ConvertStringToDatetime(),

            _ => null
        };

        private List<OfferContingencyDetail> GetInspectionData(Offer offer, string typeKey)
        {
            return offer.Contingencies
                .FirstOrDefault(a => a.TypeKey == typeKey)?
                .OfferContingencyDetails
                .Where(a => a.IsActive)
                .ToList()
                ?? new List<OfferContingencyDetail>();
        }
    }
}
