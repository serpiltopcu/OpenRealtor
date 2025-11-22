using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OpenRealtor.Application.Methods.Query.Offer.GetDetail
{
    public class GetDetailDto
    {
        public string Id { get; set; }
        public string PropertyAddress { get; set; }
        public string PropertyUsingTypeKey { get; set; }
        public decimal? PurchasePrice { get; set; }
        public DateOnly? OfferValidityDate { get; set; }
        public string OfferValidityTime { get; set; }
        public string PayOptionTypeKey { get; set; }
        public int? DownPayment { get; set; }
        public decimal? InitialDeposit { get; set; }
        public decimal? AdditionalDeposit { get; set; }
        public DateOnly? PSSignDate { get; set; }
        public DateOnly? ClosingDate { get; set; }
        public string ClosingTime { get; set; }
        public List<OfferDocumentModel> PreApprovalDocuments { get; set; }
        public List<OfferDocumentModel> CheckDocuments { get; set; }
        public OfferContingencyModel ContingencyData { get; set; }
        public OfferEscalationClauseModel EscalationClause { get; set; }
        public OfferCoBuyerModel CoBuyer { get; set; }
        public OfferBuyerModel Buyer { get; set; }
        public string ReferralSourceTypeKey { get; set; }
        public string ReferralOtherText { get; set; }
        public int CurrentStep { get; set; }
        public string StatusKey { get; set; }
        public string BuyerCommissionRate { get; set; }
        public bool IsFirstOffer { get; set; }
    }

    public class OfferBuyerModel : OfferBuyerInfo
    {
        public bool WillBuyWithSomeoneElse { get; set; }
        public string SignatureImage { get; set; }
        public DateTime? SignatureAt { get; set; }
    }

    public class OfferBuyerInfo
    {
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string Email { get; set; }
        public string PhoneNumber { get; set; }
        public string Address { get; set; }
    }

    public class OfferCoBuyerModel : OfferBuyerInfo
    {
        public bool IsSameAddressWithBuyer { get; set; }
    }


    public class OfferEscalationClauseModel
    {
        public bool IsSelect { get; set; }
        public decimal? MaximumOfferPrice { get; set; }
        public decimal? IncrementAmount { get; set; }
    }

    public class OfferDocumentModel
    {
        public string Id { get; set; }
        public string DocumentId { get; set; }
        public byte[] File { get; set; }
        public string ContentType { get; set; }
        public string FileName { get; set; }
    }

    public class OfferContingencyModel
    {
        public OfferInspectionContingency Inspection { get; set; } = new OfferInspectionContingency();
        public OfferContingencyInfoModel Mortgage { get; set; } = new OfferContingencyInfoModel();
        public OfferContingencyInfoModel Pest { get; set; } = new OfferContingencyInfoModel();
        public OfferContingencyInfoModel Radon { get; set; } = new OfferContingencyInfoModel();
        public OfferLeadPaintContingency LeadPaint { get; set; } = new OfferLeadPaintContingency();
        public OfferOtherContingency CustomContingency { get; set; } = new OfferOtherContingency();
    }


    public class OfferInspectionContingency : OfferContingencyInfoModel
    {
        public decimal? DefectAllowance { get; set; }
        public bool? IsDefectAllowance { get; set; }
    }

    public class OfferContingencyInfoModel
    {
        public bool IsSelect { get; set; }
        public DateTime? FromDate { get; set; }
        public DateTime? ToDate { get; set; }
    }

    public class OfferLeadPaintContingency
    {
        public bool IsSelect { get; set; }
    }

    public class OfferOtherContingency
    {
        public bool IsSelect { get; set; }
        public string Address { get; set; }
    }
}
