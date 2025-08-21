using OpenRealtor.Domain.Interfaces;
using Shared.Dto;
using Shared.Dto.General;
using Shared.Interfaces;
using System.Net;
using System.Net.Mail;
using System.Net.Mime;

namespace Shared.Services
{
    public class MailService(ICurrentUserService currentUserService, IConfigSettingService configSettingService, IOpenRealtorContext context) : IMailService
    {
        private DateTime _sysdate;
        private string _error = null;
        public string GenerateOtp(int length = 6)
        {
            var rng = new Random();
            return string.Concat(Enumerable.Range(0, length).Select(_ => rng.Next(0, 10).ToString()));
        }

        public async Task<DefaultResponse> SendMail(string toEmail, string subject, string body, byte[] attachment = null, long? userId = null)
        {
            MailMessage message = new();
            try
            {
                toEmail = toEmail ?? configSettingService.GetSenderEmail();

                message = new MailMessage
                {
                    From = new MailAddress("no-reply@opentrue.com", "Opentrue"),
                    Subject = subject,
                    Body = body,
                    IsBodyHtml = true
                };
                message.To.Add(toEmail ?? configSettingService.GetSenderEmail());

                message.CC.Add(new MailAddress(configSettingService.GetSenderEmail()));

                if (attachment != null)
                {
                    var ms = new MemoryStream(attachment);
                    var newAttachment = new Attachment(ms, $"Offer-{DateTime.Now:MM-dd-yyyy}.pdf", MediaTypeNames.Application.Pdf);
                    message.Attachments.Add(newAttachment);
                }

                using SmtpClient smtp = new("smtp.gmail.com", 587)
                {
                    Credentials = new NetworkCredential(
                        configSettingService.GetSenderEmail(),
                        configSettingService.GetSenderEmailPassword()
                    ),
                    EnableSsl = true
                };

                _sysdate = DateTime.UtcNow;

                await smtp.SendMailAsync(message);

            }
            catch (Exception ex)
            {
                _error = ex.InnerException?.Message ?? ex.Message;
            }

            AddEmailLog(message, _error == null, toEmail, _error);

            if (_error == null)
                return DefaultResponse.Successful();
            else
                return DefaultResponse.FailureText(_error);
        }

        private void AddEmailLog(MailMessage mail, bool isSuccess, string toEmail, string exception, long? userId = null)
        {
            context.EmailHistories.Add(new OpenRealtor.Domain.Entities.Users.EmailHistory()
            {
                Body = mail.Body,
                RecipientEmail = toEmail,
                SenderEmail = configSettingService.GetSenderEmail(),
                SentDate = _sysdate,
                DmlDate = DateTime.UtcNow,
                DmlUserId = userId ?? currentUserService.GetUserId(),
                DmlType = DmlTypeModel.Insert,
                UserId = userId ?? (currentUserService.GetUserId() != 0 ? currentUserService.GetUserId() : null),
                StatusKey = isSuccess ? "S" : "F",
                ErrorMessage = exception,
                Subject = mail.Subject,
                IsActive = true
            });

            context.SaveChanges();
        }

        private async Task<string> GetTemplate(string type, CancellationToken cancellationToken)
        {
            string templatePath;
            switch (type)
            {
                case "Otp":
                    templatePath = Path.Combine(Directory.GetCurrentDirectory(), "Templates", "OtpEmailTemplate.html");
                    return await File.ReadAllTextAsync(templatePath, cancellationToken);
                case "ConfirmEmail":
                    templatePath = Path.Combine(Directory.GetCurrentDirectory(), "Templates", "ConfirmEmailTemplate.html");
                    return await File.ReadAllTextAsync(templatePath, cancellationToken);
                case "PdfSender":
                    templatePath = Path.Combine(Directory.GetCurrentDirectory(), "Templates", "PdfSender.html");
                    return await File.ReadAllTextAsync(templatePath, cancellationToken);
                case "PdfCoBuyerNeedSign":
                    templatePath = Path.Combine(Directory.GetCurrentDirectory(), "Templates", "PdfCoBuyerNeedSign.html");
                    return await File.ReadAllTextAsync(templatePath, cancellationToken);
                case "PdfCoBuyerSender":
                    templatePath = Path.Combine(Directory.GetCurrentDirectory(), "Templates", "PdfCoBuyerSender.html");
                    return await File.ReadAllTextAsync(templatePath, cancellationToken);
                case "PdfReceive":
                    templatePath = Path.Combine(Directory.GetCurrentDirectory(), "Templates", "PdfReceive.html");
                    return await File.ReadAllTextAsync(templatePath, cancellationToken);
                case "ForgotPassword":
                    templatePath = Path.Combine(Directory.GetCurrentDirectory(), "Templates", "ForgotPasswordTemplate.html");
                    return await File.ReadAllTextAsync(templatePath, cancellationToken);
                default:
                    return null;
            }
        }

        public async Task<string> GetConfirmEmailBody(string fullName, string code, CancellationToken cancellationToken)
        {
            string template = await GetTemplate(EmailTypeModel.ConfirmEmail, cancellationToken);

            string actionLink = GetConfirmActionLink(code);
            template = template.Replace("{{FullName}}", fullName);
            template = template.Replace("{{ConfirmLink}}", actionLink);
            return template;
        }

        public async Task<string> GetPdfSenderEmailBody(string fullName, CancellationToken cancellationToken)
        {
            return await GetBasicEmailBody(fullName, EmailTypeModel.PdfSender, cancellationToken);
        }

        public async Task<string> GetPdfCoBuyerNeedSignEmailBody(string fullName, string offerId, CancellationToken cancellationToken)
        {
            string template = await GetBasicEmailBody(fullName, EmailTypeModel.PdfCoBuyerNeedSign, cancellationToken);
            template = template.Replace("{{Link}}", $"{configSettingService.GetBaseUrl()}/dashboard/offers/detail/{offerId}");
            return template;
        }

        public async Task<string> GetCompletedPdfSenderEmailBody(string fullName, CancellationToken cancellationToken)
        {
            return await GetBasicEmailBody(fullName, EmailTypeModel.CompletedPdfSender, cancellationToken);

        }

        private async Task<string> GetBasicEmailBody(string fullName, string type, CancellationToken cancellationToken)
        {
            string template = await GetTemplate(type, cancellationToken);
            template = template.Replace("{{FullName}}", fullName);
            return template;
        }

        public async Task<string> GetPdfCoBuyerEmailBody(string fullName, CancellationToken cancellationToken)
        {
            return await GetBasicEmailBody(fullName, EmailTypeModel.PdfCoBuyerSender, cancellationToken);
        }

        public async Task<string> GetPdfReceiveEmailBody(string fullName, CancellationToken cancellationToken)
        {
            var template = await GetBasicEmailBody(fullName, EmailTypeModel.PdfReceive, cancellationToken);
            template = template.Replace("{{Date}}", DateTime.Now.ToLongDateString());
            return template;
        }

        public async Task<string> GetForgotPasswordEmailBody(string fullName, string code, CancellationToken cancellationToken)
        {
            var template = await GetBasicEmailBody(fullName, EmailTypeModel.ForgotPassword, cancellationToken);
            template = template.Replace("{{ResetLink}}", GetResetLink(code));
            return template;
        }

        public async Task<string> GetOtpEmailBody(string otpCode, CancellationToken cancellationToken)
        {
            string template = await GetTemplate(EmailTypeModel.Otp, cancellationToken);
            template = template.Replace("{{OTP_CODE}}", otpCode);
            return template;
        }

        public string GetSubjectTitle(string type, DateTime? date = null)
        {
            return type switch
            {
                "Otp" => "Your One-Time Verification Code",
                "ForgotPassword" => "Forgot your password? Here’s the reset link",
                "ConfirmEmail" => "Please confirm your email",
                "PdfCoBuyerNeedSign" => "Please sign your offer document",
                "PdfSender" => "📤 A New Offer Has Been Created – PDF Attached",
                "CompletedPdfSender" => "📤 Cobuyer has signed your PDF – PDF Attached",
                "PdfCoBuyerSender" => "Your Offer PDF Document is Ready – PDF Attached",
                "PdfReceive" => $"A new Offer created  on {date.Value.ToLongDateString()}",
                _ => "📧 Notification from Our System"
            };
        }

        public string GetConfirmActionLink(string code)
        {
            return $"{configSettingService.GetBaseUrl()}confirmemail?code={code}";
        }

        public string GetResetLink(string code)
        {
            return $"{configSettingService.GetBaseUrl()}reset-password?token={code}";
        }
    }
}
