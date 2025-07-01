using MediatR;
using Shared.Dto;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OpenRealtor.Application.Methods.Command.Offer.AddOffer
{
    public class AddOfferCommand : IRequest<DefaultResponse>
    {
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
        public List<AddOfferDocumentModel> PreApprovalDocuments { get; set; }
        public List<AddOfferDocumentModel> InitialDepositDocuments { get; set; }
        public AddOfferContingencyModel ContingencyData { get; set; }
        public AddOfferEscalationClauseModel EscalationClause { get; set; }
        public AddOfferCoBuyerModel CoBuyer { get; set; }
        public AddOfferBuyerModel Buyer { get; set; }
        public string ReferralSourceTypeKey { get; set; }
        public string ReferralOtherText { get; set; }
    }

    public class AddOfferBuyerModel: AddOfferBuyerInfo
    {
        public bool WillBuyWithSomeoneElse { get; set; }
        public string SignatureImage { get; set; }
        public string SignatureAt { get; set; }
    }

    public class AddOfferBuyerInfo
    {
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string Email { get; set; }
        public string PhoneNumber { get; set; }
        public string Address { get; set; }
    }

    public class AddOfferCoBuyerModel : AddOfferBuyerInfo
    {
        public bool IsSameAddressWithBuyer { get; set; }
    }


    public class AddOfferEscalationClauseModel
    {
        public bool IsSelect { get; set; }
        public decimal? MaximumOfferPrice { get; set; }
        public decimal? IncrementAmount { get; set; }
    }

    public class AddOfferDocumentModel
    {
        public long? Id { get; set; }
        public byte[] File { get; set; }
        public string ContentType { get; set; }
        public string FileName { get; set; }
    }

    public class AddOfferContingencyModel
    {
        public AddOfferInspectionContingency Inspection { get; set; } = new AddOfferInspectionContingency();
        public AddOfferContingencyInfoModel Mortgage { get; set; } = new AddOfferContingencyInfoModel();
        public AddOfferContingencyInfoModel Pest { get; set; } = new AddOfferContingencyInfoModel();
        public AddOfferContingencyInfoModel Radon { get; set; } = new AddOfferContingencyInfoModel();
        public AddOfferLeadPaintContingency LeadPaint { get; set; } = new AddOfferLeadPaintContingency();
        public AddOfferOtherContingency CustomContingency { get; set; } = new AddOfferOtherContingency();
    }


    public class AddOfferInspectionContingency : AddOfferContingencyInfoModel
    {
        public decimal? DefectAllowance { get; set; }
        public bool IsDefectAllowance { get; set; }
    }

    public class AddOfferContingencyInfoModel
    {
        public bool IsSelect { get; set; }
        public string FromDate { get; set; }
        public string ToDate { get; set; }
    }

    public class AddOfferLeadPaintContingency
    {
        public bool IsSelect { get; set; }
    }

    public class AddOfferOtherContingency
    {
        public bool IsSelect { get; set; }
        public string Address { get; set; }
    }
}
