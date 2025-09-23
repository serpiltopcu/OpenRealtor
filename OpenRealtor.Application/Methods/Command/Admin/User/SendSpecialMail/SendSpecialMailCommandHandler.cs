using MediatR;
using Microsoft.IdentityModel.Tokens;
using OpenRealtor.Application.Common.Interfaces;
using OpenRealtor.Domain.Interfaces;
using Shared.Dto;
using Shared.Interfaces;

namespace OpenRealtor.Application.Methods.Command.Admin.User.SendSpecialMail
{
    public class SendSpecialMailCommandHandler(IOpenRealtorContext context, IAdminService adminService, IMailService mailService) : IRequestHandler<SendSpecialMailCommand, DefaultResponse>
    {
        public async Task<DefaultResponse> Handle(SendSpecialMailCommand request, CancellationToken cancellationToken)
        {
            return await SendSpecialMail(request, cancellationToken);
        }

        private async Task<DefaultResponse> SendSpecialMail(SendSpecialMailCommand request, CancellationToken cancellationToken)
        {
            if (!adminService.IsAdmin())
                return DefaultResponse.Failure("Admin:YouAreNotAdmin");

            var userData = await context.Users.FindAsync([request.UserId], cancellationToken: cancellationToken);

            if (userData == null)
                return DefaultResponse.Failure("UserNotFound");

            if (request.Mail.IsNullOrEmpty())
                request.Mail = userData.Email;

            return await mailService.SendMail([request.Mail], request.Subject, request.Body,  null, request.UserId);
        }
    }
}
