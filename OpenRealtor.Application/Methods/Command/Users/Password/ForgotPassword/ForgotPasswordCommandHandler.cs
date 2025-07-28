using MediatR;
using Microsoft.EntityFrameworkCore;
using OpenRealtor.Domain.Entities.Users;
using OpenRealtor.Domain.Interfaces;
using Shared.Dto;
using Shared.Dto.General;
using Shared.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OpenRealtor.Application.Methods.Command.Users.Password.ForgotPassword
{
    public class ForgotPasswordCommandHandler(IOpenRealtorContext context, IMailService mailService) : IRequestHandler<ForgotPasswordCommand, DefaultResponse>
    {
        public async Task<DefaultResponse> Handle(ForgotPasswordCommand request, CancellationToken cancellationToken)
        {
            return await ForgotPassword(request, cancellationToken);
        }

        private async Task<DefaultResponse> ForgotPassword(ForgotPasswordCommand request, CancellationToken cancellationToken)
        {
            var checkUser = await context.Users.FirstOrDefaultAsync(x => x.Email == request.Email || x.PhoneNumber == request.PhoneNumber, cancellationToken);

            if (checkUser == null)
            {
                return DefaultResponse.Failure("UserNotFound");
            }

            string code = Guid.NewGuid().ToString();
            if(request.Type == "email")
            {
                _ = await context.EmailValidations.AddAsync(new()
                {
                    IsActive = true,
                    Code = code,
                    ExpireDate = DateTime.UtcNow.AddDays(1),
                    DmlDate = DateTime.UtcNow,
                    DmlType = DmlTypeModel.Insert,
                    Email = checkUser.Email
                }, cancellationToken);

                string template = await mailService.GetForgotPasswordEmailBody($"{checkUser.Name} {checkUser.LastName}", code, cancellationToken);
                string subject = mailService.GetSubjectTitle(EmailTypeModel.ForgotPassword);

                await mailService.SendMail(checkUser.Email, subject, template);
            }
            else
            {
                //sms templatei girilecek
            }
        
            await context.SaveChangesAsync(cancellationToken);

            return DefaultResponse.Successful();
        }
    }
}
