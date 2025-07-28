using MediatR;
using Microsoft.EntityFrameworkCore;
using OpenRealtor.Domain.Interfaces;
using Shared.Dto;
using Shared.Dto.General;
using Shared.Interfaces;

namespace OpenRealtor.Application.Methods.Command.Users.AddRating
{
    public class AddRatingCommandHandler(IOpenRealtorContext context, ICurrentUserService currentUserService) : IRequestHandler<AddRatingCommand, DefaultResponse>
    {

        public async Task<DefaultResponse> Handle(AddRatingCommand request, CancellationToken cancellationToken)
        {
            return await AddRatingHandle(request, cancellationToken);
        }

        private async Task<DefaultResponse> AddRatingHandle(AddRatingCommand request, CancellationToken cancellationToken)
        {
            await context.UserRatings.AddAsync(new Domain.Entities.General.UserRating()
            {
                UserId = currentUserService.GetUserId(),
                Rating = request.Rating,
                Comment = request.Comment,
                CreatedDate = DateTime.UtcNow
            }, cancellationToken);

            await context.SaveChangesAsync(cancellationToken);
            return DefaultResponse.Successful();
        }
    }
}