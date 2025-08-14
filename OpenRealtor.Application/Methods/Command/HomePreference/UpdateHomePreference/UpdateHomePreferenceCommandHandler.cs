using MediatR;
using Microsoft.EntityFrameworkCore;
using OpenRealtor.Domain.Interfaces;
using Shared.Dto;
using Shared.Dto.HomePreference;
using Shared.Helper;
using Shared.Interfaces;

namespace OpenRealtor.Application.Methods.Command.HomePreference.UpdateHomePreference
{

    public class UpdateHomePreferenceCommandHandler(IOpenRealtorContext context, ICurrentUserService currentUserService) : IRequestHandler<UpdateHomePreferenceCommand, DefaultResponse>
    {
        public async Task<DefaultResponse> Handle(UpdateHomePreferenceCommand request, CancellationToken cancellationToken)
        {
            return await UpdateHomePreference(request, cancellationToken);
        }

        private async Task<DefaultResponse> UpdateHomePreference(UpdateHomePreferenceCommand request, CancellationToken cancellationToken)
        {
            long? id = EncryptDecryptHelper.Decrypt(request.Id);

            var entity = await context.HomeSearchPreferences
                .FirstOrDefaultAsync(x => x.Id == id, cancellationToken);

            if (entity == null)
                return DefaultResponse.Failure("PreferenceIsNotFound!");

            var transaction = await context.Database.BeginTransactionAsync(cancellationToken);
            try
            {
                entity.MinPrice = request.MinPrice;
                entity.MaxPrice = request.MaxPrice;
                entity.HomeTypeKeys = JoinOrNull(request.HomeTypeKeys);
                entity.BuyingTimeframeKey = request.BuyingTimeframeKey;
                entity.WantToLiveInKeys = JoinOrNull(request.WantToLiveInKeys);
                entity.BedroomCountKey = request.BedroomCountKey;
                entity.BathroomCountKey = request.BathroomCountKey;
                entity.MustToHaveKeys = JoinOrNull(request.MustToHaveKeys);
                entity.NewMustOptions = JoinOrNull(request.NewMustOptions);
                entity.NiceToHaveKeys = JoinOrNull(request.NiceToHaveKeys);
                entity.NewNiceOptions = JoinOrNull(request.NewNiceOptions);
                entity.Name = request.Name;
                entity.Email = request.Email;
                entity.Phone = request.PhoneNumber;
                entity.IsProvidedRegister = request.IsProvidedRegister;

                entity.DmlDate = DateTime.UtcNow;
                entity.DmlUserId = currentUserService.GetUserId();

                await context.HomeSearchPreferenceLogs.AddAsync(Domain.Entities.HomeSearchPreferences.HomeSearchPreference.AddLog(entity), cancellationToken);
                await context.SaveChangesAsync(cancellationToken);

                await transaction.CommitAsync(cancellationToken);

                return DefaultResponse.Successful();
            }
            catch (Exception ex)
            {
                await transaction.RollbackAsync(cancellationToken);

                return DefaultResponse.FailureText(ex?.InnerException?.Message);
            }
        }

        private static string? JoinOrNull(string[] items)
            => (items == null || items.Length == 0)
                ? null
                : string.Join(",", items.Where(s => !string.IsNullOrWhiteSpace(s)).Select(s => s.Trim()));
    }
}

