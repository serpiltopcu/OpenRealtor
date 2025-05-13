using MediatR;
using OpenRealtor.Domain.Interfaces;
using Shared.Dto;
using Shared.Dto.ContactUs;
using Shared.Interfaces;

namespace OpenRealtor.Application.Methods.Command.Contact.AddContactRequest
{
    public class AddContactRequestCommandHandler(IOpenRealtorContext context, ICurrentUserService currentUserService) : IRequestHandler<AddContactRequestCommand, DefaultResponse>
    {
        public async Task<DefaultResponse> Handle(AddContactRequestCommand request, CancellationToken cancellationToken)
        {
            return await AddContactRequest(request, cancellationToken);
        }

        private async Task<DefaultResponse> AddContactRequest(AddContactRequestCommand request, CancellationToken cancellationToken)
        {
            await context.ContactRequests.AddAsync(new Domain.Entities.General.ContactRequest()
            {
                Name = request.Name,
                Email = request.Email,
                Message = request.Message,
                CreatedByUserId = currentUserService.GetUserId(),
                CreatedDate = DateTime.UtcNow,
                IsActive = true,
                StatusKey = ContacStatusKey.New
            }, cancellationToken);

            await context.SaveChangesAsync(cancellationToken);

            return DefaultResponse.Successful();
        }
    }
}
