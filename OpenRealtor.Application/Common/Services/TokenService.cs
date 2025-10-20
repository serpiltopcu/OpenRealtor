using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using OpenRealtor.Application.Common.Interfaces;
using OpenRealtor.Domain.Entities.Users;
using OpenRealtor.Domain.Interfaces;
using Shared.Dto;
using Shared.Dto.General;
using Shared.Dto.UserModels;
using Shared.Interfaces;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace OpenRealtor.Application.Common.Services
{
    public class TokenService(IOptions<CustomTokenOption> options, IOpenRealtorContext context, ICurrentUserService currentUserService) : ITokenService
    {
        private readonly CustomTokenOption tokenOption = options.Value;
        public TokenDto CreateToken(string userId, string name, string roleType = UserRoleTypeKeyModel.Customer)
        {
            var tokenExpiration = DateTime.Now.AddMinutes(tokenOption.TokenExpiration);
            var refreshTokenExpiration = tokenExpiration.AddMinutes(3);
            var securityKey = new SymmetricSecurityKey(Encoding.UTF8
                           .GetBytes(tokenOption.SecurityKey));

            SigningCredentials signingCredentials = new(securityKey, SecurityAlgorithms.HmacSha256Signature);

            string tokenCode = Guid.NewGuid().ToString();

            JwtSecurityToken jwtSecurityToken = new(
                    issuer: tokenOption.Issuer,
                    expires: tokenExpiration,
                    notBefore: DateTime.Now,
                    claims: GetClaims(userId, name, tokenCode, roleType, tokenOption.Audience),
                    signingCredentials: signingCredentials
                );

            JwtSecurityToken jwtSecurityRefreshToken = new JwtSecurityToken(
                     issuer: tokenOption.Issuer,
                     expires: refreshTokenExpiration,
                     notBefore: DateTime.Now,
                     claims: GetClaims(userId, name, tokenCode, roleType, tokenOption.Audience),
                     signingCredentials: signingCredentials
                     );


            var handler = new JwtSecurityTokenHandler();

            var token = handler.WriteToken(jwtSecurityToken);
            var refreshToken = handler.WriteToken(jwtSecurityRefreshToken);

            var tokenDto = new TokenDto
            {
                Token = token,
                TokenExpiration = tokenExpiration,
                RefreshToken = refreshToken,
                RefreshTokenExpiration = refreshTokenExpiration,
                TokenCode = tokenCode
            };

            if (!string.IsNullOrEmpty(userId) && userId != "0" && !string.IsNullOrEmpty(currentUserService.GetClientCode()))
            {
                var exists = context.UserTokenLogs.Where(s => s.DeviceId == currentUserService.GetClientCode() &&
                                                                     s.UserId == long.Parse(userId) &&
                                                                     s.IsActive)
                                                         .ToList();
                exists.ForEach(x => { x.IsActive = false; });

                context.SaveChanges();
            }
            return tokenDto;    
        }

        private IEnumerable<Claim> GetClaims(string userId, string name, string tokenCode, string roleType, List<string> audiences)
        {
            var userList = new List<Claim> {
            new(ClaimTypes.Name,name),
            new("UserId", userId),
            new("TokenCode",tokenCode),
            new(ClaimTypes.Role, roleType ?? UserRoleTypeKeyModel.Customer),
            new(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString())
            };

            userList.AddRange(audiences.Select(x => new Claim(JwtRegisteredClaimNames.Aud, x)));
            return userList;
        }

        public bool ValidateToken(string token, CustomTokenOption tokenOption)
        {
            var mySecurityKey = new SymmetricSecurityKey(Encoding.ASCII.GetBytes(tokenOption.SecurityKey));
            var myIssuer = tokenOption.Issuer;
            var myAudience = tokenOption.Audience;
            var tokenHandler = new JwtSecurityTokenHandler();
            try
            {
                _ = tokenHandler.ValidateToken(token, new TokenValidationParameters
                {
                    ValidateIssuerSigningKey = true,
                    ValidateIssuer = true,
                    ValidateAudience = true,
                    ValidIssuer = myIssuer,
                    ValidAudience = myAudience[0],
                    IssuerSigningKey = mySecurityKey,
                    ValidateLifetime = true,
                    ClockSkew = TimeSpan.Zero
                }, out SecurityToken validatedToken);
            }
            catch
            {
                return false;
            }
            return true;
        }

        public void CreateUserTokenLog(long userId, TokenDto tokenDto)
        {
            try
            {

            context.UserTokenLogs.Add(new UserTokenLog()
            {
                IsActive = true,
                CreatedByUserId = userId,
                CreatedDate = DateTime.Now,
                ClientIp = currentUserService.GetIpAddress(),
                DeviceId = currentUserService.GetClientCode(),
                Language = currentUserService.GetLanguage(),
                LoginDate = DateTime.Now,
                ExpireDate = tokenDto.TokenExpiration,
                TokenCode = tokenDto.TokenCode,
                UserId = userId
            });
            context.SaveChanges();
            }
            catch (Exception ex)
            {
                var mes = ex;
                throw;
            }
        }
    }
}
