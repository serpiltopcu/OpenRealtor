using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OpenRealtor.Application.Common.Dto.OfferMail
{
    public record EmailMessage(
     string To,
     string Subject,
     string HtmlBody,
     string UniqueKey 
 );

    public enum OfferEventType
    {
        AfterAcceptance,
        BeforeDeadline,
        BeforeClosing
    }

    public enum OfferDeadlineType
    {
        InspectionDeadline,
        PestInspectionDeadline,
        RadonTestDeadline,

        InspectionContingencyDeadline,
        PestContingencyDeadline,
        RadonContingencyDeadline,

        LoanApplicationDeadline,
        LoanCommitmentDeadline
    }
}
