using MediatR;
using OpenRealtor.Application.Common.Interfaces;
using Shared.Dto;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;

namespace OpenRealtor.Application.Methods.Command.Users.Token.RefreshToken
{
    public class RefreshTokenCommandHandler( ITokenService tokenService) : IRequestHandler<RefreshTokenCommand, DefaultResponse<RefreshTokenDto>>
    {
        public async Task<DefaultResponse<RefreshTokenDto>> Handle(RefreshTokenCommand request, CancellationToken cancellationToken)
        {
            return await RefreshToken(request, cancellationToken);
        }

        private async Task<DefaultResponse<RefreshTokenDto>> RefreshToken(RefreshTokenCommand request, CancellationToken cancellationToken)
        {
            var handler = new JwtSecurityTokenHandler();
            var readToken = handler.ReadJwtToken(request.RefreshToken);
            var payload = readToken.Payload;

            var tokenDto = tokenService.CreateToken(payload["UserId"].ToString(), payload[ClaimTypes.Name].ToString());

            tokenService.CreateUserTokenLog(Convert.ToInt64(payload["UserId"].ToString()), tokenDto);

            var RefreshTokenDto = new RefreshTokenDto
            {
                Token = tokenDto.Token,
                RefreshToken = tokenDto.RefreshToken,
            };

            return DefaultResponse<RefreshTokenDto>.Successful(RefreshTokenDto);
        }
    }
}
