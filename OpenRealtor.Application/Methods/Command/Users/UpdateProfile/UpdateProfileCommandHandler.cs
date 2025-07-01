using MediatR;
using OpenRealtor.Application.Common.Interfaces;
using OpenRealtor.Application.Methods.Command.Users.Login;
using OpenRealtor.Domain.Interfaces;
using Shared.Dto;
using Shared.Dto.General;
using Shared.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OpenRealtor.Application.Methods.Command.Users.UpdateProfile
{
    public class UpdateProfileCommandHandler(IOpenRealtorContext context, ICurrentUserService currentUserService) : IRequestHandler<UpdateProfileCommand, DefaultResponse>
    {
        public async Task<DefaultResponse> Handle(UpdateProfileCommand request, CancellationToken cancellationToken)
        {
            return await UpdateProfile(request, cancellationToken);
        }

        private async Task<DefaultResponse> UpdateProfile(UpdateProfileCommand request, CancellationToken cancellationToken)
        {
            var user = await context.Users.FindAsync(new object[] { currentUserService.GetUserId() }, cancellationToken: cancellationToken);

            if (user == null)
            {
                return DefaultResponse.Failure("User not found");
            }

            user.Name = request.FirstName;
            user.LastName = request.LastName;
            user.Email = request.Email;
            user.PhoneNumber = request.PhoneNumber;

            user.DmlDate = DateTime.UtcNow;
            user.DmlType = DmlTypeModel.Update;
            user.DmlUserId = currentUserService.GetUserId();

            await context.SaveChangesAsync(cancellationToken);

            return DefaultResponse.Successful();
        }
    }
}
