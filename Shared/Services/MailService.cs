using OpenRealtor.Domain.Interfaces;
using Shared.Dto;
using Shared.Dto.General;
using Shared.Interfaces;
using System.Net;
using System.Net.Mail;
using System.Net.Mime;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace Shared.Services
{
    public class MailService(ICurrentUserService currentUserService, IConfigSettingService configSettingService, IOpenRealtorContext context) : IMailService
    {
        private string _error = null;
        public string GenerateOtp(int length = 6)
        {
            var rng = new Random();
            return string.Concat(Enumerable.Range(0, length).Select(_ => rng.Next(0, 10).ToString()));
        }

        public async Task<DefaultResponse> SendMail(List<string> toEmails, string subject, string body, List<MailAttachmentInfoModel> files = null, long? userId = null)
        {
            MailMessage message = new();
            try
            {
                toEmails = toEmails ?? [configSettingService.GetSenderEmail()];

                message = new MailMessage
                {
                    From = new MailAddress("no-reply@opentrue.com", "Opentrue"),
                    Subject = subject,
                    Body = body,
                    IsBodyHtml = true
                };

                foreach (var email in toEmails)
                {
                    message.To.Add(email);
                }

                message.Bcc.Add(new MailAddress(configSettingService.GetSenderEmail()));

                if (files != null && files.Count>0)
                {
                    foreach (var item in files)
                    {
                        var ms = new MemoryStream(item.File);
                        var newAttachment = new Attachment(ms, item.Name, MediaTypeNames.Application.Pdf);
                        message.Attachments.Add(newAttachment);
                    }
                }

                using SmtpClient smtp = new("smtp.gmail.com", 587)
                {
                    Credentials = new NetworkCredential(
                        configSettingService.GetSenderEmail(),
                        configSettingService.GetSenderEmailPassword()
                    ),
                    EnableSsl = true
                };

                await smtp.SendMailAsync(message);

            }
            catch (Exception ex)
            {
                _error = ex.InnerException?.Message ?? ex.Message;
            }

            AddEmailLog(message, _error == null, string.Join(", ", toEmails), _error, files);

            if (_error == null)
                return DefaultResponse.Successful();
            else
                return DefaultResponse.FailureText(_error);
        }

        private void AddEmailLog(MailMessage mail, bool isSuccess, string toEmail, string exception, List<MailAttachmentInfoModel> files, long? userId = null)
        {
            string fileIds = null;

            if(files != null)
            {
                fileIds = string.Join(", ", files.Select(a=>a.Id));
            }
            context.EmailHistories.Add(new OpenRealtor.Domain.Entities.Users.EmailHistory()
            {
                Body = mail.Body,
                RecipientEmail = toEmail,
                SenderEmail = configSettingService.GetSenderEmail(),
                SentDate = DateTime.UtcNow,
                DmlDate = DateTime.UtcNow,
                DmlUserId = userId ?? currentUserService.GetUserId(),
                DmlType = DmlTypeModel.Insert,
                UserId = userId ?? (currentUserService.GetUserId() != 0 ? currentUserService.GetUserId() : null),
                StatusKey = isSuccess ? "S" : "F",
                ErrorMessage = exception,
                Subject = mail.Subject,
                IsActive = true,
                AttachmentIds = fileIds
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
                case "ReceivedBuyer":
                    templatePath = Path.Combine(Directory.GetCurrentDirectory(), "Templates", "ReceivedBuyer.html");
                    return await File.ReadAllTextAsync(templatePath, cancellationToken);
                case "CompletedPdfSender":
                    templatePath = Path.Combine(Directory.GetCurrentDirectory(), "Templates", "CompletedPdfSender.html");
                    return await File.ReadAllTextAsync(templatePath, cancellationToken);
                case "PdfCoBuyerNeedSign":
                    templatePath = Path.Combine(Directory.GetCurrentDirectory(), "Templates", "PdfCoBuyerNeedSign.html");
                    return await File.ReadAllTextAsync(templatePath, cancellationToken);
                case "PdfReceive":
                    templatePath = Path.Combine(Directory.GetCurrentDirectory(), "Templates", "PdfReceive.html");
                    return await File.ReadAllTextAsync(templatePath, cancellationToken);
                case "WaitingCoBuyerSignReceivedBuyer":
                    templatePath = Path.Combine(Directory.GetCurrentDirectory(), "Templates", "WaitingCoBuyerSign-ReceivedBuyer.html");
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



        private async Task<string> GetBasicEmailBody(string fullName, string type, CancellationToken cancellationToken)
        {
            string template = await GetTemplate(type, cancellationToken);
            template = template.Replace("{{FullName}}", fullName);
            return template;
        }

        // 1) GENEL AMAÇLI TEK METOD
        public async Task<string> GetEmailBody(
            string type,
            CancellationToken ct,
            IDictionary<string, string> tokens = null)
        {
            var template = await GetTemplate(type, ct) ?? string.Empty;

            var bag = new Dictionary<string, string>
            {
                ["FullName"] = null,
                ["CoBuyerFullName"] = null,
                ["Address"] = null,
                ["Date"] = DateTime.UtcNow.ToLongDateString(),
                ["Link"] = null,
                ["ConfirmLink"] = null,
                ["ResetLink"] = null,
                ["OTP_CODE"] = null,
                ["OfferId"] = null,
            };

            if (tokens != null)
                foreach (var kv in tokens) bag[kv.Key] = kv.Value;

            foreach (var kv in bag)
                template = template.Replace("{{" + kv.Key + "}}", kv.Value ?? string.Empty);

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

        public string GetSubjectTitle(string type, string address = null, DateTime? date = null)
        {
            string addStr = address!= null ? address.Substring(0, 10)  : null;
            return type switch
            {
                "Otp" => "Opentrue - Your One-Time Verification Code",
                "ForgotPassword" => "Opentrue - Forgot your password? Here’s the reset link",
                "ConfirmEmail" => "Opentrue - Please confirm your email",
                "PdfCoBuyerNeedSign" => $"Opentrue - We Received Your Offer for {addStr}..",
                "ReceivedBuyer" => $"Opentrue - We Received Your Offer for {addStr}..",
                "WaitingCoBuyerSign-ReceivedBuyer" => $"Opentrue - Your Signature Is Needed to Complete the Offer for {addStr}..",
                "CompletedPdfSender" => $"Opentrue - All Signatures Complete for {addStr}..",
                "PdfReceive" => $"Opentrue - A new Offer created  on {date.Value.ToLongDateString()}",
                _ => "Notification from Our System"
            };
        }

        public string GetConfirmActionLink(string code)
        {
            return $"{configSettingService.GetBaseUrl()}confirmemail?code={code}";
        }

        public string GetOfferDetailLink(string offerId)
        {
            return $"{configSettingService.GetBaseUrl()}/dashboard/offers/detail/{offerId}";
        }

        public string GetOfferPdfLink(string offerId)
        {
            return $"{configSettingService.GetBaseUrl()}/dashboard/offers/pdf/{offerId}";
        }

        public string GetResetLink(string code)
        {
            return $"{configSettingService.GetBaseUrl()}reset-password?token={code}";
        }
    }
}
