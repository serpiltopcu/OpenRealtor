using MediatR;
using Microsoft.EntityFrameworkCore;
using OpenRealtor.Application.Common.Services;
using OpenRealtor.Application.Methods.Command.Users.Logout;
using OpenRealtor.Domain.Interfaces;
using Shared.Dto;
using Shared.Dto.General;
using Shared.Interfaces;
using Shared.Services;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OpenRealtor.Application.Methods.Command.Users.Logout
{
    public class LogoutCommandHandler(ICurrentUserService currentUserService, TokenService tokenService, IOpenRealtorContext context) : IRequestHandler<LogoutCommand, DefaultResponse>
    {
        public async Task<DefaultResponse> Handle(LogoutCommand request, CancellationToken cancellationToken)
        {
            return await Logout(request, cancellationToken);
        }

        private async Task<DefaultResponse> Logout(LogoutCommand request, CancellationToken cancellationToken)
        {
            var userId = currentUserService.GetUserId();
            var deviceId = currentUserService.GetClientCode();

            if (userId != 0)
            {
                var exists = await context.UserTokenLogs.Where(s => s.DeviceId == deviceId &&
                                                                     s.UserId == userId &&
                                                                     s.IsActive)
                                                         .ToListAsync(cancellationToken);

                exists.ForEach(x => { x.IsActive = false; x.DmlDate = DateTime.Now; x.DmlUserId = userId; x.DmlType = DmlTypeModel.Update; });

                await context.SaveChangesAsync(cancellationToken);

                return DefaultResponse.Successful();
            }
            return DefaultResponse.Failure("UserIsNotFound");
        }
    }
}
