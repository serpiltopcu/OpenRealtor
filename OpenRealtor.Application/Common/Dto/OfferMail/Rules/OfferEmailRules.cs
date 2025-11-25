using OpenRealtor.Application.Common.Services.OfferEmail;
using OpenRealtor.Domain.Entities.Offers;
using Shared.Dto.OfferModel;

namespace OpenRealtor.Application.Common.Dto.OfferMail.Rules
{
    public class InitialDepositSameDayRule : OfferEmailRuleBase
    {
        protected override string TemplateKey => "initial_deposit_due";
        protected override int OffsetDays => 0;
        protected override OfferEventType TriggerType => OfferEventType.AfterAcceptance;
        protected override OfferDeadlineType? DeadlineType => null;
    }

    public class HomeInspectionDayAfterRule : OfferEmailRuleBase
    {
        protected override string TemplateKey => "home_inspection_schedule";
        protected override int OffsetDays => 1;
        protected override OfferEventType TriggerType => OfferEventType.AfterAcceptance;
        protected override OfferDeadlineType? DeadlineType => OfferDeadlineType.InspectionDeadline;

        protected override bool ShouldRunForOffer(Offer offer)
        {
            return offer.Contingencies?
                .Any(c =>
                    c.TypeKey == ContingencyTypeKeyModel.Inspection &&
                    c.OfferContingencyDetails.Any(d => d.IsActive)) == true;
        }
    }

    public class PestInspectionSameDayAsHomeInspectionRule : OfferEmailRuleBase
    {
        protected override string TemplateKey => "pest_inspection_reminder";
        protected override int OffsetDays => 1;
        protected override OfferEventType TriggerType => OfferEventType.AfterAcceptance;
        protected override OfferDeadlineType? DeadlineType => OfferDeadlineType.PestInspectionDeadline;

        protected override bool ShouldRunForOffer(Offer offer)
        {
            return offer.Contingencies?
                .Any(c =>
                    c.TypeKey == ContingencyTypeKeyModel.PEST &&
                    c.OfferContingencyDetails.Any(d => d.IsActive)) == true;
        }
    }

    public class RadonTestDay2AfterAcceptanceRule : OfferEmailRuleBase
    {
        protected override string TemplateKey => "radon_test_recommended";
        protected override int OffsetDays => 2;
        protected override OfferEventType TriggerType => OfferEventType.AfterAcceptance;
        protected override OfferDeadlineType? DeadlineType => OfferDeadlineType.RadonTestDeadline;

        protected override bool ShouldRunForOffer(Offer offer)
        {
            return offer.Contingencies?
                .Any(c =>
                    c.TypeKey == ContingencyTypeKeyModel.Radon &&
                    c.OfferContingencyDetails.Any(d => d.IsActive)) == true;
        }
    }

    public class InspectionContingencyRevocationRule : OfferEmailRuleBase
    {
        protected override string TemplateKey => "inspection_contingency_revocation";
        protected override int OffsetDays => 1;
        protected override OfferEventType TriggerType => OfferEventType.BeforeDeadline;
        protected override OfferDeadlineType? DeadlineType => OfferDeadlineType.InspectionContingencyDeadline;

        protected override bool ShouldRunForOffer(Offer offer)
        {
            return offer.Contingencies?
                .Any(c =>
                    c.TypeKey == ContingencyTypeKeyModel.Inspection &&
                    c.OfferContingencyDetails.Any(d => d.IsActive)) == true;
        }
    }

    public class PestContingencyRevocationRule : OfferEmailRuleBase
    {
        protected override string TemplateKey => "pest_contingency_revocation";
        protected override int OffsetDays => 1;
        protected override OfferEventType TriggerType => OfferEventType.BeforeDeadline;
        protected override OfferDeadlineType? DeadlineType => OfferDeadlineType.PestContingencyDeadline;

        protected override bool ShouldRunForOffer(Offer offer)
        {
            return offer.Contingencies?
                .Any(c =>
                    c.TypeKey == ContingencyTypeKeyModel.PEST &&
                    c.OfferContingencyDetails.Any(d => d.IsActive)) == true;
        }
    }

    public class RadonContingencyRevocationRule : OfferEmailRuleBase
    {
        protected override string TemplateKey => "radon_contingency_revocation";
        protected override int OffsetDays => 1;
        protected override OfferEventType TriggerType => OfferEventType.BeforeDeadline;
        protected override OfferDeadlineType? DeadlineType => OfferDeadlineType.RadonContingencyDeadline;

        protected override bool ShouldRunForOffer(Offer offer)
        {
            return offer.Contingencies?
                .Any(c =>
                    c.TypeKey == ContingencyTypeKeyModel.Radon &&
                    c.OfferContingencyDetails.Any(d => d.IsActive)) == true;
        }
    }

    public class LoanApplicationDay2AfterAcceptanceRule : OfferEmailRuleBase
    {
        protected override string TemplateKey => "loan_application_reminder";
        protected override int OffsetDays => 2;
        protected override OfferEventType TriggerType => OfferEventType.AfterAcceptance;
        protected override OfferDeadlineType? DeadlineType => OfferDeadlineType.LoanApplicationDeadline;

        protected override bool ShouldRunForOffer(Offer offer)
        {
            return offer.Contingencies?
                .Any(c =>
                    c.TypeKey == ContingencyTypeKeyModel.Mortgage &&
                    c.OfferContingencyDetails.Any(d => d.IsActive)) == true;
        }
    }

    public class LoanCommitmentOneWeekBeforeRule : OfferEmailRuleBase
    {
        protected override string TemplateKey => "loan_commitment_upcoming";
        protected override int OffsetDays => 7;
        protected override OfferEventType TriggerType => OfferEventType.BeforeDeadline;
        protected override OfferDeadlineType? DeadlineType => OfferDeadlineType.LoanCommitmentDeadline;

        protected override bool ShouldRunForOffer(Offer offer)
        {
            return offer.Contingencies?
                .Any(c =>
                    c.TypeKey == ContingencyTypeKeyModel.Mortgage &&
                    c.OfferContingencyDetails.Any(d => d.IsActive)) == true;
        }
    }

    public class FinalWalkthroughThreeDaysBeforeClosingRule : OfferEmailRuleBase
    {
        protected override string TemplateKey => "final_walkthrough_schedule";
        protected override int OffsetDays => 3;
        protected override OfferEventType TriggerType => OfferEventType.BeforeClosing;
        protected override OfferDeadlineType? DeadlineType => null;

    }

    public class ClosingDayThreeDaysBeforeRule : OfferEmailRuleBase
    {
        protected override string TemplateKey => "closing_day_3days_before";
        protected override int OffsetDays => 3;
        protected override OfferEventType TriggerType => OfferEventType.BeforeClosing;
        protected override OfferDeadlineType? DeadlineType => null;
    }
    public class ClosingDaySameDayRule : OfferEmailRuleBase
    {
        protected override string TemplateKey => "closing_day_same_day";
        protected override int OffsetDays => 0;
        protected override OfferEventType TriggerType => OfferEventType.BeforeClosing;
        protected override OfferDeadlineType? DeadlineType => null;
    }


}
