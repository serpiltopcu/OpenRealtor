using MediatR;
using Microsoft.EntityFrameworkCore;
using OpenRealtor.Domain.Interfaces;
using Shared.Dto;
using Shared.Interfaces;

namespace OpenRealtor.Application.Methods.Query.User.CheckResetPasswordToken
{
    public class CheckResetPasswordTokenQueryHandler(IOpenRealtorContext context) : IRequestHandler<CheckResetPasswordTokenQuery, DefaultResponse>
    {
        public async Task<DefaultResponse> Handle(CheckResetPasswordTokenQuery request, CancellationToken cancellationToken)
        {
            return await CheckToken(request, cancellationToken);
        }

        private async Task<DefaultResponse> CheckToken(CheckResetPasswordTokenQuery request, CancellationToken cancellationToken)
        {
            var checkToken = await context.EmailValidations.FirstOrDefaultAsync(x => x.Code == request.Token && !x.IsUsed && x.ExpireDate >= DateTime.Now, cancellationToken);

            //if (checkToken == null)
            //{
            //    return DefaultResponse.Failure("TokenIsNotValid");
            //}

            return DefaultResponse.Successful();
        }
    }
}
