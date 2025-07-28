using MediatR;
using OpenRealtor.Domain.Interfaces;
using Shared.Dto;
using Shared.Dto.General;
using Shared.Helper;
using Shared.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OpenRealtor.Application.Methods.Command.HomePreference.DeleteHomePreference
{
    public class DeleteHomePreferenceCommandHandler(IOpenRealtorContext context, ICurrentUserService currentUserService) : IRequestHandler<DeleteHomePreferenceCommand, DefaultResponse>
    {
        public async Task<DefaultResponse> Handle(DeleteHomePreferenceCommand request, CancellationToken cancellationToken)
        {
            return await DeleteHomePreference(request, cancellationToken);
        }

        private async Task<DefaultResponse> DeleteHomePreference(DeleteHomePreferenceCommand request, CancellationToken cancellationToken)
        {
            var id = EncryptDecryptHelper.Decrypt(request.Id);
            if (id == null)
                return DefaultResponse.Failure("HomePreferenceIsNotFound");

            var homePreference = await context.HomeSearchPreferences.FindAsync([id], cancellationToken: cancellationToken);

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
