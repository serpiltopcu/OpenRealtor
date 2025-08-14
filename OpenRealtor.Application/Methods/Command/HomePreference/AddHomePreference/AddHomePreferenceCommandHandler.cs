using MediatR;
using OpenRealtor.Domain.Interfaces;
using Shared.Dto;
using Shared.Dto.HomePreference;
using Shared.Interfaces;

namespace OpenRealtor.Application.Methods.Command.HomePreference.AddHomePreference
{

    public class AddHomePreferenceCommandHandler(IOpenRealtorContext context, ICurrentUserService currentUserService) : IRequestHandler<AddHomePreferenceCommand, DefaultResponse>
    {
        public async Task<DefaultResponse> Handle(AddHomePreferenceCommand request, CancellationToken cancellationToken)
        {
            return await AddHomePreference(request, cancellationToken);
        }

        private async Task<DefaultResponse> AddHomePreference(AddHomePreferenceCommand request, CancellationToken cancellationToken)
        {
            var transaction = await context.Database.BeginTransactionAsync(cancellationToken);
            try
            {

                var dto = new Domain.Entities.HomeSearchPreferences.HomeSearchPreference()
                {
                    BedroomCountKey = request.BedroomCountKey,
                    BuyingTimeframeKey = request.BuyingTimeframeKey,
                    MustToHaveKeys = string.Join(",", request.MustToHaveKeys),
                    Name = request.Name,
                    Email = request.Email,
                    NiceToHaveKeys = string.Join(",", request.NiceToHaveKeys),
                    WantToLiveInKeys = string.Join(",", request.WantToLiveInKeys),
                    MinPrice = request.MinPrice,
                    MaxPrice = request.MaxPrice,
                    IsProvidedRegister = request.IsProvidedRegister,
                    HomeTypeKeys = string.Join(",", request.HomeTypeKeys),
                    BathroomCountKey = request.BathroomCountKey,
                    NewMustOptions = request.NewMustOptions != null ? string.Join(",", request.NewMustOptions) : null,
                    NewNiceOptions = request.NewNiceOptions != null ? string.Join(",", request.NewNiceOptions) : null,
                    Phone = request.PhoneNumber,
                    IsActive = true,
                    CreatedByUserId = currentUserService.GetUserId(),
                    CreatedDate = DateTime.UtcNow,
                    StatusKey = HomePreferenceStatusKeyModel.New,

                };
                await context.HomeSearchPreferences.AddAsync(dto, cancellationToken);
                await context.SaveChangesAsync(cancellationToken);

                await context.HomeSearchPreferenceLogs.AddAsync(Domain.Entities.HomeSearchPreferences.HomeSearchPreference.AddLog(dto), cancellationToken);

                await context.ReferralSources.AddAsync(new Domain.Entities.General.ReferralSource()
                {
                    HomeSearchPreferenceId = dto.Id,
                    IsActive = true,
                    SourceKey = request.ReferralSourceKey,
                    OtherText = request.ReferralSourceOther,
                    CreatedDate = DateTime.UtcNow,
                    CreatedByUserId = currentUserService.GetUserId()
                }, cancellationToken);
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
    }
}

