using Shared.Dto;
using Shared.Dto.General;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Shared.Interfaces
{
    public interface IMailService
    {
        string GenerateOtp(int length = 6);
        Task<DefaultResponse> SendMail(List<string> toEmails, string subject, string body, List<MailAttachmentInfoModel> files = null, long? userId = null, string uniqueKey = null);
        string GetSubjectTitle(string type, string address = null, DateTime? date = null);
        Task<string> GetEmailBody(
            string type,
            CancellationToken ct,
            IDictionary<string, string> tokens = null);
        Task<string> GetConfirmEmailBody(string fullName, string code, CancellationToken cancellationToken);
        Task<string> GetOtpEmailBody(string otpCode, CancellationToken cancellationToken);
        Task<string> GetForgotPasswordEmailBody(string fullName, string code, CancellationToken cancellationToken);
        string GetOfferDetailLink(string offerId);
        string GetOfferPdfLink(string offerId);
    }
}
