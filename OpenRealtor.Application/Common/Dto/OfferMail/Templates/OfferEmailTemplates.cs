using OpenRealtor.Domain.Entities.Offers;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OpenRealtor.Application.Common.Dto.OfferMail.Templates
{
    public static class OfferEmailTemplates
    {
        public static (string subject, string body) Render(string key, OfferEmailContext ctx)
        {
            string D(DateTime? dt) => dt?.ToString("yyyy-MM-dd") ?? "-";

            return key switch
            {
                "initial_deposit_due" => (
                    "Initial Deposit Due – Secure Your Offer",
                    $"""
                <p>Congratulations {ctx.Offer?.Buyer?.FirstName} {ctx.Offer?.Buyer?.LastName}! Your offer has been accepted.</p>
                <p>To move forward, please submit your earnest money deposit within a day to seller's agent.</p>
                <p>Need help? We're here for you.</p>
                """
                ),

                "home_inspection_schedule" => (
                    "Time to Schedule Your Home Inspection",
                    $"""
                <p>A home inspection helps ensure the home is in good condition before you commit.</p>
                <p><b>Inspection deadline:</b> {D(ctx.InspectionDeadline)}</p>
                <p>Tip: Hire a licensed inspector and book ASAP.</p>
                <p>Need inspector recommendations? We can help.</p>
                """
                ),

                "pest_inspection_reminder" => (
                    "Pest Inspection Reminder",
                    $"""
                <p>Schedule your pest (termite) inspection to avoid surprises later. It’s often required by lenders or buyers.</p>
                <p><b>Due by:</b> {D(ctx.PestInspectionDeadline)}</p>
                <p>Need help booking one? We’ve got resources.</p>
                """
                ),

                "radon_test_recommended" => (
                    "Consider a Radon Test for Safety",
                    $"""
                <p>A radon test is highly recommended to check for radioactive gas that may exist underground.</p>
                <p><b>Suggested timeframe:</b> Same day as your home inspection.</p>
                <p>It takes about 48 hours to get results.</p>
                <p>Ask your home inspector or we can help you find a certified radon testing professional.</p>
                <p><b>Complete by:</b> {D(ctx.RadonTestDeadline)}</p>
                """
                ),

                "inspection_contingency_revocation" => (
                    "Inspection Contingency – Action Needed",
                    $"""
                <p>If your inspection revealed issues, now is the time to negotiate or withdraw.</p>
                <p><b>Contingency deadline:</b> {D(ctx.InspectionContingencyDeadline)}</p>
                <p>Submit any repair requests or revoke the offer before this date.</p>
                <p>Reach out if you’re unsure how to proceed.</p>
                """
                ),

                "pest_contingency_revocation" => (
                    "Pest Inspection Follow-Up",
                    $"""
                <p>If any pest issues were found, now is the time to act.</p>
                <p><b>Contingency revocation deadline:</b> {D(ctx.PestContingencyDeadline)}</p>
                <p>Submit a repair request or walk away if needed.</p>
                <p>Questions? We’re here to help you review the results.</p>
                """
                ),

                "radon_contingency_revocation" => (
                    "Radon Test Results – Action Needed",
                    $"""
                <p>If your radon levels are above safe thresholds (4.0 pCi/L), you can request remediation or cancel.</p>
                <p><b>Contingency revocation deadline:</b> {D(ctx.RadonContingencyDeadline)}</p>
                <p>Let us know if you want to negotiate with the seller or need help interpreting the report.</p>
                """
                ),

                "loan_application_reminder" => (
                    "Mortgage Application Reminder",
                    $"""
                <p>Submit your full loan application so your lender can begin underwriting.</p>
                <p><b>Deadline:</b> {D(ctx.LoanApplicationDeadline)}</p>
                <p>Already have a lender? Great. If not, we can suggest some options.</p>
                """
                ),

                "loan_commitment_upcoming" => (
                    "Mortgage Commitment Coming Up",
                    $"""
                <p>Has your lender issued full loan approval?</p>
                <p><b>Deadline:</b> {D(ctx.LoanCommitmentDeadline)}</p>
                <p>Check with your loan officer and send us confirmation when ready.</p>
                """
                ),

                "final_walkthrough_schedule" => (
                    "Schedule Your Final Walkthrough",
                    $"""
                <p>You're almost there! Do a final check to ensure the home’s condition hasn’t changed.</p>
                <p>Look for repairs, damages, and clean-out status.</p>
                <p><b>Recommended date:</b> {D(ctx.FinalWalkthroughDate ?? ctx.ClosingDate?.AddDays(-1))}</p>
                <p>Let us know if you want support during this step.</p>
                """
                ),

                "closing_day_3days_before" => (
                    "Closing Day Is Almost Here!",
                    $"""
                <p>Final steps:</p>
                <ul>
                  <li>Bring photo ID</li>
                  <li>Arrange closing funds (wire or certified check)</li>
                  <li>Know where and when to show up</li>
                </ul>
                <p><b>Date:</b> {D(ctx.ClosingDate)}</p>
                """
                ),

                "closing_day_same_day" => (
                    "Today Is Closing Day!",
                    $"""
                <p>Today is closing day — congrats {ctx.Offer?.Buyer?.FirstName} {ctx.Offer?.Buyer?.LastName}!</p>
                <p>Bring your photo ID and be ready to sign.</p>
                <p><b>Date:</b> {D(ctx.ClosingDate)}</p>
                """
                ),

                _ => throw new ArgumentOutOfRangeException(nameof(key), key, "Unknown template key")
            };
        }
    }


}
