using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using OpenRealtor.Domain.Entities.Base;

namespace OpenRealtor.Domain.Entities.Offers
{
    public class OfferDetail : BaseEntityOnlyDml
    {
        public long OfferId { get; set; }
        [ForeignKey("OfferId")]
        public Offer Offer { get; set; }
        public DateTime LoanApplicationDate { get; set; }
        public DateTime LoanCommitmentDate { get; set; }
        public DateTime InspectionDate { get; set; }
        public DateTime InspectionRevokeDate { get; set; }
        public DateTime DefectAllowanceDate { get; set; }
        public DateTime PestInspectionDate { get; set; }
        public DateTime PestInspectionRevokeDate { get; set; }
        public string Note { get; set; }
    }
}
