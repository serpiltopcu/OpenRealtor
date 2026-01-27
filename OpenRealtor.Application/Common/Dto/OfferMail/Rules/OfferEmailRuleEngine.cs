using OpenRealtor.Application.Common.Interfaces;
using OpenRealtor.Domain.Entities.Offers;

namespace OpenRealtor.Application.Common.Dto.OfferMail.Rules
{
    public class OfferEmailRuleEngine
    {
        private readonly List<IOfferEmailRule> _rules =
        [
            new InitialDepositSameDayRule(),

            new HomeInspectionDayAfterRule(),
            new PestInspectionSameDayAsHomeInspectionRule(),
            new RadonTestDay2AfterAcceptanceRule(),

            new InspectionContingencyRevocationRule(),
            new PestContingencyRevocationRule(),
            new RadonContingencyRevocationRule(),

            new LoanApplicationDay2AfterAcceptanceRule(),
            new LoanCommitmentOneWeekBeforeRule(),

            new FinalWalkthroughThreeDaysBeforeClosingRule(),
            new ClosingDayThreeDaysBeforeRule(),
            new ClosingDaySameDayRule()
        ];

        public IEnumerable<EmailMessage> Evaluate(IEnumerable<Offer> offers, DateTime utcNow)
        {
            foreach (var offer in offers)
            {
                foreach (var rule in _rules)
                {
                    if (rule.IsMatch(offer, utcNow))
                        yield return rule.BuildMessage(offer);
                }
            }
        }
    }

}
