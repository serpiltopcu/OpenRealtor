using MediatR;
using OpenRealtor.Application.Common.Interfaces;
using OpenRealtor.Domain.Interfaces;
using Shared.Dto;
using Shared.Dto.General;
using Shared.Interfaces;

namespace OpenRealtor.Application.Methods.Command.Admin.HomePreference.DeleteHomePreference
{
    public class DeleteHomePreferenceCommandHandler(IOpenRealtorContext context, IAdminService adminService, ICurrentUserService currentUserService) : IRequestHandler<DeleteHomePreferenceCommand, DefaultResponse>
    {
        public async Task<DefaultResponse> Handle(DeleteHomePreferenceCommand request, CancellationToken cancellationToken)
        {
            return await DeleteHomePreference(request, cancellationToken);
        }

        private async Task<DefaultResponse> DeleteHomePreference(DeleteHomePreferenceCommand request, CancellationToken cancellationToken)
        {
            if (!adminService.IsAdmin())
                return DefaultResponse.Failure("Admin:YouAreNotAdmin");

            var homePreference = await context.HomeSearchPreferences.FindAsync([request.Id], cancellationToken: cancellationToken);

            if(homePreference == null) return DefaultResponse.Failure("HomePreferenceIsNotFound");

            homePreference.IsActive = false;
            homePreference.DmlDate = DateTime.UtcNow;
            homePreference.DmlType = DmlTypeModel.Delete;
            homePreference.DmlUserId = currentUserService.GetUserId();

            await context.HomeSearchPreferenceLogs.AddAsync(Domain.Entities.HomeSearchPreferences.HomeSearchPreference.AddLog(homePreference), cancellationToken);

            await context.SaveChangesAsync(cancellationToken);
            return DefaultResponse.Successful();
        }
    }
}
