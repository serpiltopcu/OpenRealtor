using Shared.Dto;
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
        Task<DefaultResponse> SendMail(string toEmail, string subject, string body, byte[] attachment = null, long? userId = null);
        string GetSubjectTitle(string type, DateTime? date = null);
        Task<string> GetConfirmEmailBody(string fullName, string code, CancellationToken cancellationToken);
        Task<string> GetOtpEmailBody(string otpCode, CancellationToken cancellationToken);
        Task<string> GetPdfSenderEmailBody(string fullName, CancellationToken cancellationToken);
        Task<string> GetPdfReceiveEmailBody(string fullName, CancellationToken cancellationToken);
        Task<string> GetForgotPasswordEmailBody(string fullName, string code, CancellationToken cancellationToken);
        Task<string> GetPdfCoBuyerNeedSignEmailBody(string fullName, string offerId, CancellationToken cancellationToken);
        Task<string> GetPdfCoBuyerEmailBody(string fullName, CancellationToken cancellationToken);
        Task<string> GetCompletedPdfSenderEmailBody(string fullName, CancellationToken cancellationToken);
    }
}
