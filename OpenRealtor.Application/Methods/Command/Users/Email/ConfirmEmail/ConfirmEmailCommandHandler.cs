using MediatR;
using Microsoft.EntityFrameworkCore;
using OpenRealtor.Application.Common.Interfaces;
using OpenRealtor.Domain.Interfaces;
using Shared.Dto;
using Shared.Dto.General;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OpenRealtor.Application.Methods.Command.Users.Email.ConfirmEmail
{
    public class ConfirmEmailCommandHandler(IOpenRealtorContext context) : IRequestHandler<ConfirmEmailCommand, DefaultResponse>
    {
        public async Task<DefaultResponse> Handle(ConfirmEmailCommand request, CancellationToken cancellationToken)
        {
            return await ConfirmEmail(request, cancellationToken);
        }

        private async Task<DefaultResponse> ConfirmEmail(ConfirmEmailCommand request, CancellationToken cancellationToken)
        {
            var validation = await context.EmailValidations.FirstOrDefaultAsync(x => x.Code == request.Code && x.ExpireDate >= DateTime.Now, cancellationToken);

            if (validation == null)
            {
                return DefaultResponse.Failure("User:TokenInvalidOrExpire");
            }

            validation.DmlDate = DateTime.UtcNow;
            validation.DmlType = DmlTypeModel.Update;
            validation.IsUsed = true;

            var user = await context.Users.FirstOrDefaultAsync(x => x.Id == validation.UserId, cancellationToken);
            if (user != null)
            {
                user.IsEmailVerified = true;
                user.DmlUserId = validation.UserId;
                user.DmlDate = DateTime.UtcNow;
                user.DmlType = DmlTypeModel.Update;
            }

            await context.SaveChangesAsync(cancellationToken);

            return DefaultResponse.Successful();
        }
    }
}
