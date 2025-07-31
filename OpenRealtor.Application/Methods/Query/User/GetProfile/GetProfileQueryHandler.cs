using MediatR;
using OpenRealtor.Domain.Interfaces;
using Shared.Dto;
using Shared.Interfaces;

namespace OpenRealtor.Application.Methods.Query.User.GetProfile
{
  public  class GetProfileQueryHandler(IOpenRealtorContext context, ICurrentUserService currentUserService): IRequestHandler<GetProfileQuery, DefaultResponse<GetProfileDto>>
    {
        public async Task<DefaultResponse<GetProfileDto>> Handle(GetProfileQuery request, CancellationToken cancellationToken)
        {
            return await GetProfile(request, cancellationToken);
        }

        private async Task<DefaultResponse<GetProfileDto>> GetProfile(GetProfileQuery request, CancellationToken cancellationToken)
        {
            var user = await context.Users.FindAsync(new object[] { currentUserService.GetUserId() }, cancellationToken: cancellationToken);

            if (user == null)
            {
                return DefaultResponse<GetProfileDto>.Failure("User not found");
            }

            return DefaultResponse<GetProfileDto>.Successful(new GetProfileDto
            {
                FirstName = user.Name,
                LastName = user.LastName,
                Name = user.Name,
                Email = user.Email,
                PhoneNumber = user.PhoneNumber,
                IsMailVerification = user.IsEmailVerified,
                IsPhoneVerification = user.IsPhoneVerified,
                Address = user.Address,
            });
        }
    }
}
