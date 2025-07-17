using Google.Apis.Auth;
using MediatR;
using Microsoft.EntityFrameworkCore;
using OpenRealtor.Application.Common.Interfaces;
using OpenRealtor.Application.Methods.Command.Users.Email.LoginWithProvider;
using OpenRealtor.Application.Methods.Command.Users.Login;
using OpenRealtor.Domain.Interfaces;
using Shared.Dto;
using Shared.Dto.General;
using Shared.Dto.UserModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OpenRealtor.Application.Methods.Command.Users.Email.LoginWithProviderWithProvider
{
    internal class LoginWithProviderWithProviderCommandHandler(IOpenRealtorContext context, ITokenService tokenService) : IRequestHandler<LoginWithProviderCommand, DefaultResponse<LoginWithProviderDto>>
    {
        public async Task<DefaultResponse<LoginWithProviderDto>> Handle(LoginWithProviderCommand request, CancellationToken cancellationToken)
        {
            return await LoginWithProvider(request, cancellationToken);
        }

        private async Task<DefaultResponse<LoginWithProviderDto>> LoginWithProvider(LoginWithProviderCommand request, CancellationToken cancellationToken)
        {
            GoogleJsonWebSignature.Payload payload = null;

            if (request.ProviderTypeKey == ProviderTypeModel.Gmail)
            {
                try
                {
                    payload = await GoogleJsonWebSignature.ValidateAsync(request.IdToken);
                }
                catch
                {
                    return DefaultResponse<LoginWithProviderDto>.Failure("InvalidGoogleToken");
                }
            }

            var user = await context.Users.FirstOrDefaultAsync(x => x.Email == payload.Email, cancellationToken);

            if (user == null)
            {
                user = new Domain.Entities.Users.User
                {
                    Email = payload.Email,
                    Name = payload.Name,
                    LastName = payload.FamilyName,
                    ProviderTypeKey = request.ProviderTypeKey,
                    CreatedDate = DateTime.UtcNow,
                    DmlType = DmlTypeModel.Insert
                };

                await context.SaveChangesAsync(cancellationToken);
            }

            var tokenDto = tokenService.CreateToken(user.Id.ToString(), user.Name);

            tokenService.CreateUserTokenLog(user.Id, tokenDto);

            //var loginDto = new LoginWithProviderDto
            //{
            //    Token = tokenDto.Token,
            //    User = new LoginWithProviderInfo()
            //    {
            //        Email = user.Email,
            //        Name = user.Name,
            //        Id = user.Id
            //    },
            //};

            return DefaultResponse<LoginWithProviderDto>.Successful(new LoginWithProviderDto());
        }
    }
}