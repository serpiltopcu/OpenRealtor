using MediatR;
using OpenRealtor.Domain.Interfaces;
using Shared.Dto;
using Shared.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OpenRealtor.Application.Methods.Command.ReferAFriend
{
    public class ReferAFriendCommandHandler(IOpenRealtorContext context, ICurrentUserService currentUserService) : IRequestHandler<ReferAFriendCommand, DefaultResponse>
    {
        public async Task<DefaultResponse> Handle(ReferAFriendCommand request, CancellationToken cancellationToken)
        {
            return await ReferAFriend(request, cancellationToken);
        }

        private async Task<DefaultResponse> ReferAFriend(ReferAFriendCommand request, CancellationToken cancellationToken)
        {
            await context.ReferAFriends.AddAsync(new Domain.Entities.General.ReferAFriend()
            {
                CreatedDate = DateTime.UtcNow,
                TheirEmail = request.TheirEmail,
                TheirName = request.TheirName,
                YourEmail = request.YourEmail,
                YourName = request.YourName,
                CreatedByUserId = currentUserService.GetUserId()
            }, cancellationToken);

            await context.SaveChangesAsync(cancellationToken);

            return DefaultResponse.Successful();
        }
    }
}
