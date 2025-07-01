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
        public string PropertyUsingTypeKey { get; set; }
        public decimal PurchasePrice { get; set; }
        public string OfferValidityDate { get; set; }
        public string OfferValidityTime { get; set; }
        public string PayOptionTypeKey { get; set; }
        public int? DownPayment { get; set; }
        public decimal InitialDeposit { get; set; }
        public decimal AdditionalDeposit { get; set; }
        public string PSSignDate { get; set; }
        public string ClosingDate { get; set; }
        public string ClosingTime { get; set; }
        public List<UpdateOfferDocumentModel> PreApprovalDocumentss { get; set; }
        public List<UpdateOfferDocumentModel> InitialDepositDocuments { get; set; }
        public UpdateOfferContingencyModel ContingencyData { get; set; }
        public UpdateOfferEscalationClauseModel EscalationClause { get; set; }
        public UpdateOfferCoBuyerModel CoBuyer { get; set; }
        public UpdateOfferBuyerModel Buyer { get; set; }
    }

    public class UpdateOfferBuyerModel : UpdateOfferBuyerInfo
    {
        public bool WillBuyWithSomeoneElse { get; set; }
        public string SignatureImage { get; set; }
        public string SignatureAt { get; set; }
    }

    public class UpdateOfferBuyerInfo
    {
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string Email { get; set; }
        public string PhoneNumber { get; set; }
        public string Address { get; set; }
    }

    public class UpdateOfferCoBuyerModel : UpdateOfferBuyerInfo
    {
        public bool IsSameAddressWithBuyer { get; set; }
    }


    public class UpdateOfferEscalationClauseModel
    {
        public bool IsSelect { get; set; }
        public decimal MaximumOfferPrice { get; set; }
        public decimal IncrementAmount { get; set; }
    }

    public class UpdateOfferDocumentModel
    {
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
        public string FromDate { get; set; }
        public string ToDate { get; set; }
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
