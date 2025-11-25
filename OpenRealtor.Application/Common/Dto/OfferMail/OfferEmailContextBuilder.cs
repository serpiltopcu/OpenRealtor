using OpenRealtor.Domain.Entities.Offers;
using Shared.Dto.OfferModel;
using Shared.Helper;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OpenRealtor.Application.Common.Dto.OfferMail
{
    public class OfferEmailContextBuilder
    {
        public OfferEmailContext Build(Offer offer)
        {
            return new OfferEmailContext
            {
                Offer = offer,

                InspectionDeadline = GetDeadline(offer, OfferDeadlineType.InspectionDeadline),
                PestInspectionDeadline = GetDeadline(offer, OfferDeadlineType.PestInspectionDeadline),
                RadonTestDeadline = GetDeadline(offer, OfferDeadlineType.RadonTestDeadline),

                InspectionContingencyDeadline = GetDeadline(offer, OfferDeadlineType.InspectionContingencyDeadline),
                PestContingencyDeadline = GetDeadline(offer, OfferDeadlineType.PestContingencyDeadline),
                RadonContingencyDeadline = GetDeadline(offer, OfferDeadlineType.RadonContingencyDeadline),

                LoanApplicationDeadline = GetDeadline(offer, OfferDeadlineType.LoanApplicationDeadline),
                LoanCommitmentDeadline = GetDeadline(offer, OfferDeadlineType.LoanCommitmentDeadline),

                ClosingDate = offer.DmlDate, // sende neredeyse o
            };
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
