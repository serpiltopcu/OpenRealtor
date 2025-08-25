using MediatR;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using OpenRealtor.Domain.Entities.Users;
using OpenRealtor.Domain.Interfaces;
using Shared.Dto;
using Shared.Dto.General;
using Shared.Interfaces;

namespace OpenRealtor.Application.Methods.Command.Users.Email.SendConfirmEmail
{
    public class SendConfirmEmailCommandHandler(IOpenRealtorContext context, ICurrentUserService currentUserService, IConfigSettingService configSettingService, IMailService mailService) : IRequestHandler<SendConfirmEmailCommand, DefaultResponse>
    {
        private readonly long _userId = currentUserService.GetUserId();
        public async Task<DefaultResponse> Handle(SendConfirmEmailCommand request, CancellationToken cancellationToken)
        {
            return await SendConfirmEmail(request, cancellationToken);
        }

        private async Task<DefaultResponse> SendConfirmEmail(SendConfirmEmailCommand request, CancellationToken cancellationToken)
        {
            var validation = await context.EmailValidations.FirstOrDefaultAsync(x => x.IsActive && x.Email == request.Email, cancellationToken);

            if (validation != null)
            {
                validation.DmlDate = DateTime.UtcNow;
                validation.DmlType = DmlTypeModel.Update;
                validation.IsActive = false;
                validation.DmlUserId = _userId;
            }

            string code = Guid.NewGuid().ToString();

            var userInfo = await context.Users
                .FirstAsync(a => a.Id == _userId, cancellationToken);

            if(!request.Email.IsNullOrEmpty() && request.Email.Trim()!= userInfo.Email.Trim())
            {
                userInfo.Email = request.Email.Trim();
                userInfo.DmlDate = DateTime.UtcNow;
                userInfo.DmlType = DmlTypeModel.Update;

                await context.UserLogs.AddAsync(User.AddLog(userInfo), cancellationToken);
            }

            _ = await context.EmailValidations.AddAsync(new ()
            {
                IsActive = true,
                Code = code,
                ExpireDate = DateTime.UtcNow.AddDays(1),
                UserId = _userId,
                DmlDate = DateTime.UtcNow,
                DmlType = DmlTypeModel.Insert,
                DmlUserId = _userId,
                Email =request.Email ?? userInfo.Email,
                TypeKey = EmailTypeModel.ConfirmEmail
            }, cancellationToken);

            string template = await mailService.GetConfirmEmailBody($"{userInfo.Name} {userInfo.LastName}", code, cancellationToken);
            string subject = mailService.GetSubjectTitle(EmailTypeModel.ConfirmEmail);

            await mailService.SendMail([userInfo.Email], subject, template);
            await context.SaveChangesAsync(cancellationToken);

            return DefaultResponse.Successful();
        }
    }
}
