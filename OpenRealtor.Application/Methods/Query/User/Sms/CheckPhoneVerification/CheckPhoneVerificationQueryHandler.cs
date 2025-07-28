using MediatR;
using Microsoft.EntityFrameworkCore;
using OpenRealtor.Domain.Interfaces;
using Shared.Dto;
using Shared.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OpenRealtor.Application.Methods.Query.User.Sms.CheckPhoneVerification
{
    public class CheckPhoneVerificationQueryHandler(IOpenRealtorContext context, ICurrentUserService currentUserService) : IRequestHandler<CheckPhoneVerificationQuery, DefaultResponse<bool>>
    {
        public async Task<DefaultResponse<bool>> Handle(CheckPhoneVerificationQuery request, CancellationToken cancellationToken)
        {
            return await CheckPhoneVerification(request, cancellationToken);
        }

        private async Task<DefaultResponse<bool>> CheckPhoneVerification(CheckPhoneVerificationQuery request, CancellationToken cancellationToken)
        {
            var check = await context.Users.AnyAsync(a=>a.Id == currentUserService.GetUserId() && a.IsPhoneVerified, cancellationToken);

            return DefaultResponse<bool>.Successful(check);
        }
    }
}
