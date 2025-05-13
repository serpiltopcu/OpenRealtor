using MediatR;
using Shared.Dto;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OpenRealtor.Application.Methods.Command.Offer.UpdateOffer
{
    public class UpdateOfferCommand : IRequest<DefaultResponse>
    {
        public long OfferId { get; set; }
        public string PropertyAddress { get; set; }
        public string PropertyUsingType { get; set; }
        public decimal PurchasePrice { get; set; }
        public DateTime OfferValidityDate { get; set; }
        public bool UseLoan { get; set; }
        public int DownPayment { get; set; }
        public decimal InitialDeposit { get; set; }
        public decimal AdditionalDeposit { get; set; }
        public DateTime PSSignDate { get; set; }
        public DateTime ClosingDate { get; set; }
        public List<UpdateOfferDocumentModel> PreApprovals { get; set; }
        public List<UpdateOfferDocumentModel> PictureOfChecks { get; set; }
        public UpdateOfferContingencyModel Contingency { get; set; }
        public UpdateOfferEscalationClauseModel EscalationClause { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string Email { get; set; }
        public string PhoneNumber { get; set; }
        public string Address { get; set; }
        public bool WillBuyWithSomeoneElse { get; set; }
        public UpdateOfferCoBuyerModel CoBuyer { get; set; }



    }

    public class UpdateOfferCoBuyerModel
    {
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string Email { get; set; }
        public string PhoneNumber { get; set; }
        public bool IsSameAddressWithBuyer { get; set; }
        public string Address { get; set; }
    }


    public class UpdateOfferEscalationClauseModel
    {
        public decimal MaximumOfferPrice { get; set; }
        public decimal IncrementAmount { get; set; }
    }

    public class UpdateOfferDocumentModel
    {
        public long? Id { get; set; }
        public byte[] File { get; set; }
        public string ContentType { get; set; }
        public string FileName { get; set; }
    }

    public class UpdateOfferContingencyModel
    {
        public UpdateOfferInspectionContingency Inspection { get; set; } = new UpdateOfferInspectionContingency();
        public UpdateOfferContingencyInfoModel Mortgage { get; set; } = new UpdateOfferContingencyInfoModel();
        public UpdateOfferContingencyInfoModel Pest { get; set; } = new UpdateOfferContingencyInfoModel();
        public UpdateOfferContingencyInfoModel Radon { get; set; } = new UpdateOfferContingencyInfoModel();
        public UpdateOfferLeadPaintContingency LeadPaint { get; set; } = new UpdateOfferLeadPaintContingency();
        public UpdateOfferOtherContingency OtherContingency { get; set; } = new UpdateOfferOtherContingency();
    }


    public class UpdateOfferInspectionContingency : UpdateOfferContingencyInfoModel
    {
        public decimal DefectAllowance { get; set; }
        public bool IsDefectAllowance { get; set; }
    }

    public class UpdateOfferContingencyInfoModel
    {
        public bool IsSelect { get; set; }
        public DateTime? FromDate { get; set; }
        public DateTime? ToDate { get; set; }
    }

    public class UpdateOfferLeadPaintContingency
    {
        public bool IsSelect { get; set; }
    }

    public class UpdateOfferOtherContingency
    {
        public bool IsSelect { get; set; }
        public string Address { get; set; }
    }
}
