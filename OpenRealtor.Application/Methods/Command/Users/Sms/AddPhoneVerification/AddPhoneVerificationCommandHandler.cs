using MediatR;
using Microsoft.EntityFrameworkCore;
using OpenRealtor.Domain.Interfaces;
using Shared.Dto;
using Shared.Dto.General;
using Shared.Interfaces;

namespace OpenRealtor.Application.Methods.Command.Users.Sms.AddPhoneVerification
{
    internal class AddPhoneVerificationCommandHandler(IOpenRealtorContext context, ICurrentUserService currentUserService) : IRequestHandler<AddPhoneVerificationCommand, DefaultResponse>
    {
        private readonly long _userId = currentUserService.GetUserId();
        public async Task<DefaultResponse> Handle(AddPhoneVerificationCommand request, CancellationToken cancellationToken)
        {
            return await AddPhoneVerification(request, cancellationToken);
        }

        private async Task<DefaultResponse> AddPhoneVerification(AddPhoneVerificationCommand request, CancellationToken cancellationToken)
        {
            var user = await context.Users.FirstOrDefaultAsync(x => x.Id == currentUserService.GetUserId(), cancellationToken);
            if (user != null)
            {
                user.IsPhoneVerified = true;
                user.PhoneNumber = request.PhoneNumber;
                user.DmlUserId = currentUserService.GetUserId();
                user.DmlDate = DateTime.UtcNow;
                user.DmlType = DmlTypeModel.Update;
            }

            await context.SaveChangesAsync(cancellationToken);

            return DefaultResponse.Successful();
        }
    }
}

