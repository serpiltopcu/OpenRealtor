using OpenRealtor.Domain.Entities.Offers;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OpenRealtor.Application.Common.Dto.OfferMail
{
    public class OfferEmailContext
    {
        public Offer Offer { get; init; } = default!;

        public DateTime? InspectionDeadline { get; init; }
        public DateTime? PestInspectionDeadline { get; init; }
        public DateTime? RadonTestDeadline { get; init; }

        public DateTime? InspectionContingencyDeadline { get; init; }
        public DateTime? PestContingencyDeadline { get; init; }
        public DateTime? RadonContingencyDeadline { get; init; }

        public DateTime? LoanApplicationDeadline { get; init; }
        public DateTime? LoanCommitmentDeadline { get; init; }

        public DateTime? ClosingDate { get; init; }
        public DateTime? FinalWalkthroughDate { get; init; }
    }

}
