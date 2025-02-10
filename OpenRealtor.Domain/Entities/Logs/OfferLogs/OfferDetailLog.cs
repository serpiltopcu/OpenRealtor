using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using OpenRealtor.Domain.Entities.Base;
using OpenRealtor.Domain.Entities.Logs.BaseLog;

namespace OpenRealtor.Domain.Entities.Logs.OfferLogs;
{
    public class OfferDetailLog : BaseLogEntityOnlyDml
    {
        public long OfferId { get; set; }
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
