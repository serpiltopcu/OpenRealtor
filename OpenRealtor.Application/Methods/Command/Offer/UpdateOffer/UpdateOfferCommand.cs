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
        public List<DocumentModel> PreApprovals { get; set; }
        public List<DocumentModel> PictureOfChecks { get; set; }
        public ContingencyModel Contingency { get; set; }
        public EscalationClauseModel EscalationClause { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string Email { get; set; }
        public string PhoneNumber { get; set; }
        public string Address { get; set; }
        public bool WillBuyWithSomeoneElse { get; set; }
        public CoBuyerModel CoBuyer { get; set; }



    }

    public class CoBuyerModel
    {
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string Email { get; set; }
        public string PhoneNumber { get; set; }
        public bool IsSameAddressWithBuyer { get; set; }
        public string Address { get; set; }
    }


    public class EscalationClauseModel
    {
        public decimal MaximumOfferPrice { get; set; }
        public decimal IncrementAmount { get; set; }
    }

    public class DocumentModel
    {
        public long? Id { get; set; }
        public byte[] File { get; set; }
        public string ContentType { get; set; }
        public string FileName { get; set; }
    }

    public class ContingencyModel
    {
        public InspectionContingency Inspection { get; set; } = new InspectionContingency();
        public ContingencyInfoModel Mortgage { get; set; } = new ContingencyInfoModel();
        public ContingencyInfoModel Pest { get; set; } = new ContingencyInfoModel();
        public ContingencyInfoModel Radon { get; set; } = new ContingencyInfoModel();
        public LeadPaintContingency LeadPaint { get; set; } = new LeadPaintContingency();
        public OtherContingency OtherContingency { get; set; } = new OtherContingency();
    }


    public class InspectionContingency : ContingencyInfoModel
    {
        public decimal DefectAllowance { get; set; }
        public bool IsDefectAllowance { get; set; }
    }

    public class ContingencyInfoModel
    {
        public bool IsSelect { get; set; }
        public DateTime? FromDate { get; set; }
        public DateTime? ToDate { get; set; }
    }

    public class LeadPaintContingency
    {
        public bool IsSelect { get; set; }
    }

    public class OtherContingency
    {
        public bool IsSelect { get; set; }
        public string Address { get; set; }
    }
}
