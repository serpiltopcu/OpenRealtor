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
        public string PropertyUsingType { get; set; }
        public decimal PurchasePrice { get; set; }
        public DateTime OfferValidityDate { get; set; }
        public bool UseLoan { get; set; }
        public int DownPayment { get; set; }
        public decimal InitialDeposit { get; set; }
        public decimal AdditionalDeposit { get; set; }
        public DateTime PSSignDate { get; set; }
        public DateTime ClosingDate { get; set; }
        public List<AddOfferDocumentModel> PreApprovals { get; set; }
        public List<AddOfferDocumentModel> PictureOfChecks { get; set; }
        public AddOfferContingencyModel Contingency { get; set; }
        public AddOfferEscalationClauseModel EscalationClause { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string Email { get; set; }
        public string PhoneNumber { get; set; }
        public string Address { get; set; }
        public bool WillBuyWithSomeoneElse { get; set; }
        public AddOfferCoBuyerModel CoBuyer { get; set; }



    }

    public class AddOfferCoBuyerModel
    {
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string Email { get; set; }
        public string PhoneNumber { get; set; }
        public bool IsSameAddressWithBuyer { get; set; }
        public string Address { get; set; }
    }


    public class AddOfferEscalationClauseModel
    {
        public decimal MaximumOfferPrice { get; set; }
        public decimal IncrementAmount { get; set; }
    }

    public class AddOfferDocumentModel
    {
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
        public AddOfferOtherContingency OtherContingency { get; set; } = new AddOfferOtherContingency();
    }


    public class AddOfferInspectionContingency : AddOfferContingencyInfoModel
    {
        public decimal DefectAllowance { get; set; }
        public bool IsDefectAllowance { get; set; }
    }

    public class AddOfferContingencyInfoModel
    {
        public bool IsSelect { get; set; }
        public DateTime? FromDate { get; set; }
        public DateTime? ToDate { get; set; }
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
