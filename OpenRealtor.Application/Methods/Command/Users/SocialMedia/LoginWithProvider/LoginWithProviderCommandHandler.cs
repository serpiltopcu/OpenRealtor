using Google.Apis.Auth;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using OpenRealtor.Application.Common.Interfaces;
using OpenRealtor.Application.Methods.Command.Users.Login;
using OpenRealtor.Domain.Entities.Users;
using OpenRealtor.Domain.Interfaces;
using Shared.Dto;
using Shared.Dto.UserModels;
using Shared.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace OpenRealtor.Application.Methods.Command.Users.SocialMedia.LoginWithProvider
{
    public class LoginWithProviderCommandHandler(IOpenRealtorContext context, ITokenService tokenService, IStreamRequestService streamRequestService, IConfigSettingService
configSettingService) : IRequestHandler<LoginWithProviderCommand, DefaultResponse<LoginWithProviderDto>>
    {
        public async Task<DefaultResponse<LoginWithProviderDto>> Handle(LoginWithProviderCommand request, CancellationToken cancellationToken)
        {
            return await ExchangeToken(request, cancellationToken);
        }

        private async Task<DefaultResponse<LoginWithProviderDto>> ExchangeToken(LoginWithProviderCommand request, CancellationToken cancellationToken)
        {
            try
            {

                LoginData userData;
                if (request.Type == ProviderTypeModel.Gmail)
                {
                    var model = await VerifyGoogleTokenAsync(request.Code);

                    userData = new LoginData()
                    {
                        Email = model.Email,
                        Name = model.GivenName,
                        LastName = model.FamilyName,
                        EmailVerified = model.EmailVerified,
                        Id = model.JwtId
                    };
                }
                else
                {
                    var clientId = configSettingService.GetFacebookClientId();
                    var clientSecret = configSettingService.GetFacebookClientSecret();
                    var redirectUri = configSettingService.GetFacebookRedirectUri();

                    var tokenUrl = $"https://graph.facebook.com/v19.0/oauth/access_token" +
                                   $"?client_id={clientId}" +
                                   $"&redirect_uri={Uri.EscapeDataString(redirectUri)}" +
                                   $"&client_secret={clientSecret}" +
                                   $"&code={request.Code}";

                    var tokenResponseModel = await streamRequestService.GET(new Shared.Dto.General.StreamRequestModel()
                    {
                        Url = tokenUrl,
                    }, cancellationToken);

                    if(tokenResponseModel == null)
                        return DefaultResponse<LoginWithProviderDto>.Failure("Error");

                    var tokenResponse = JsonSerializer.Deserialize<FacebookTokenResponse>(tokenResponseModel);

                    if (tokenResponse?.access_token == null)
                        return DefaultResponse<LoginWithProviderDto>.Failure("User:TokenIsNotFound");

                    var userUrl = $"https://graph.facebook.com/me?fields=id,name,email,first_name,last_name&access_token={tokenResponse.access_token}";
                    var userModel = await streamRequestService.GET(new Shared.Dto.General.StreamRequestModel()
                    {
                        Url = userUrl
                    }, cancellationToken);

                    if (userModel == null)
                        return DefaultResponse<LoginWithProviderDto>.Failure("Error");

                    var user = JsonSerializer.Deserialize<FacebookLoginResponse>(userModel);

                    if (user.email.IsNullOrEmpty())
                    {
                        return DefaultResponse<LoginWithProviderDto>.Failure("User:EmailIsRequired");
                    }

                    userData = new LoginData()
                    {
                        Email = user.email,
                        Name = user.first_name,
                        Id = user.id,
                        LastName = user.last_name,
                        EmailVerified = !user.email.IsNullOrEmpty()
                    };
                }

                if (userData != null)
                {
                    return await Login(userData, request.Type, cancellationToken);
                }
                return DefaultResponse<LoginWithProviderDto>.FailureText("");
            }
            catch (Exception ex)
            {

                return DefaultResponse<LoginWithProviderDto>.FailureText(ex.Message);
            }

        }

        public async Task<GoogleJsonWebSignature.Payload> VerifyGoogleTokenAsync(string idToken)
        {
            var settings = new GoogleJsonWebSignature.ValidationSettings()
            {
                Audience = new List<string>() { configSettingService.GetGoogleSecretId() }
            };

            var payload = await GoogleJsonWebSignature.ValidateAsync(idToken, settings);
            return payload;
        }

        private async Task<DefaultResponse<LoginWithProviderDto>> Login(LoginData data, string typeKey, CancellationToken cancellationToken)
        {
            var user = await context.Users.FirstOrDefaultAsync(x => x.Email == data.Email, cancellationToken);

            if (user == null)
            {
                var newUser = new User
                {
                    Name = data.Name,
                    LastName = data.LastName ,
                    Email = data.Email,
                    Password = BCrypt.Net.BCrypt.HashPassword(Guid.NewGuid().ToString()),
                    IsEmailVerified = data.EmailVerified,
                    ProviderTypeKey = typeKey,
                    IsActive = true
                };

                await context.Users.AddAsync(newUser, cancellationToken);
                await context.SaveChangesAsync(cancellationToken);

                await context.UserLogs.AddAsync(User.AddLog(newUser), cancellationToken);

                user = newUser;
            }

            var tokenDto = tokenService.CreateToken(user.Id.ToString(), user.Name, user.RoleTypeKey);

            tokenService.CreateUserTokenLog(user.Id, tokenDto);

            var loginDto = new LoginWithProviderDto
            {
                Token = tokenDto.Token,
                RefreshToken = tokenDto.RefreshToken,
                User = new LoginWithProviderUserInfo()
                {
                    Email = user.Email,
                    Name = user.Name,
                    SurName = user.LastName,
                    Id = user.Id,
                    PhoneNumber = user.PhoneNumber,
                    RoleType = user.RoleTypeKey
                },
            };

            return DefaultResponse<LoginWithProviderDto>.Successful(loginDto);
        }
    }
}
