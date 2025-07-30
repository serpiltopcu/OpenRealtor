using Azure.Core;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using OpenRealtor.Application.Common.Interfaces;
using OpenRealtor.Application.Methods.Command.Users.Login;
using OpenRealtor.Application.Methods.Command.Users.Register;
using OpenRealtor.Domain.Entities.Users;
using OpenRealtor.Domain.Interfaces;
using Shared.Dto;
using Shared.Dto.UserModels;
using Shared.Interfaces;
using Shared.Services;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http.Json;
using System.Text;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;
using static System.Net.WebRequestMethods;

namespace OpenRealtor.Application.Methods.Command.Users.SocialMedia.FacebookLogin
{
    public class FacebookLoginCommandHandler(IOpenRealtorContext context, ITokenService tokenService, IStreamRequestService streamRequestService, IConfigSettingService
configSettingService) : IRequestHandler<FacebookLoginCommand, DefaultResponse<FacebookTokenDto>>
    {
        public async Task<DefaultResponse<FacebookTokenDto>> Handle(FacebookLoginCommand request, CancellationToken cancellationToken)
        {
            return await ExchangeToken(request, cancellationToken);
        }

        private async Task<DefaultResponse<FacebookTokenDto>> ExchangeToken(FacebookLoginCommand request, CancellationToken cancellationToken)
        {
            try
            {
            var clientId = configSettingService.GetFacebookClientId();
            var clientSecret = "2476c1df7ddbca45e33452f86eeec83b";
            var redirectUri = "https://victorious-grass-0ebc3dd0f.1.azurestaticapps.net/facebook-callback";

            var tokenUrl = $"https://graph.facebook.com/v19.0/oauth/access_token" +
                           $"?client_id={clientId}" +
                           $"&redirect_uri={Uri.EscapeDataString(redirectUri)}" +
                           $"&client_secret={clientSecret}" +
                           $"&code={request.Code}";

            var tokenResponseModel = await streamRequestService.GET(new Shared.Dto.General.StreamRequestModel()
            {
                Url = tokenUrl,
            }, cancellationToken);

            var tokenResponse = JsonSerializer.Deserialize<FacebookTokenResponse>(tokenResponseModel);

            if (tokenResponse?.access_token == null)
                return DefaultResponse<FacebookTokenDto>.Failure("TokenIsNotFound");

            var userUrl = $"https://graph.facebook.com/me?fields=id,name,email,first_name,last_name&access_token={tokenResponse.access_token}";
            var userModel = await streamRequestService.GET(new Shared.Dto.General.StreamRequestModel()
            {
                Url = userUrl
            }, cancellationToken);

            var user = JsonSerializer.Deserialize<FacebookLoginResponse>(userModel);

            if (user.email.IsNullOrEmpty())
            {
                return DefaultResponse<FacebookTokenDto>.Failure("EmailIsRequired");

            }

                return await Login(user, cancellationToken);
            }
            catch (Exception ex)
            {

                return DefaultResponse<FacebookTokenDto>.FailureText(ex.Message);
            }
            
        }

        private async Task<DefaultResponse<FacebookTokenDto>> Login(FacebookLoginResponse data, CancellationToken cancellationToken)
        {
            var user = await context.Users.FirstOrDefaultAsync(x => x.Email == data.email, cancellationToken);

            if (user == null)
            {
                var newUser = new User
                {
                    Name = data.first_name,
                    LastName = data.last_name,
                    Email = data.email,
                    Password = BCrypt.Net.BCrypt.HashPassword(Guid.NewGuid().ToString()),
                    IsEmailVerified = !data.email.IsNullOrEmpty(),
                    ProviderTypeKey = ProviderTypeModel.Facebook,
                    IsActive = true
                };

                await context.Users.AddAsync(newUser, cancellationToken);
                await context.SaveChangesAsync(cancellationToken);

                await context.UserLogs.AddAsync(User.AddLog(newUser), cancellationToken);

                user = newUser;
            }

            var tokenDto = tokenService.CreateToken(user.Id.ToString(), user.Name);

            tokenService.CreateUserTokenLog(user.Id, tokenDto);

            var loginDto = new FacebookTokenDto
            {
                Token = tokenDto.Token,
                User = new FacebookTokenUserInfo()
                {
                    Email = user.Email,
                    Name = user.Name,
                    Id = user.Id,
                    PhoneNumber = user.PhoneNumber
                },
            };

            return DefaultResponse<FacebookTokenDto>.Successful(loginDto);
        }
    }
}
