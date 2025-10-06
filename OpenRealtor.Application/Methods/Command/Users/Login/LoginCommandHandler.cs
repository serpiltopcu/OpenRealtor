using MediatR;
using Microsoft.EntityFrameworkCore;
using OpenRealtor.Application.Common.Interfaces;
using OpenRealtor.Application.Methods.Command.Users.Register;
using OpenRealtor.Domain.Interfaces;
using Shared.Dto;

namespace OpenRealtor.Application.Methods.Command.Users.Login;

public class LoginCommandHandler(IOpenRealtorContext context, ITokenService tokenService) : IRequestHandler<LoginCommand, DefaultResponse<LoginDto>>
{
    public async Task<DefaultResponse<LoginDto>> Handle(LoginCommand request, CancellationToken cancellationToken)
    {
        return await Login(request, cancellationToken);
    }

    private async Task<DefaultResponse<LoginDto>> Login(LoginCommand request, CancellationToken cancellationToken)
    {
        var user = await context.Users.FirstOrDefaultAsync(x => x.Email == request.Email, cancellationToken);

        if (user == null)
        {
            return DefaultResponse<LoginDto>.Failure("User:EmailNotFound");
        }

        //bool isPasswordValid = BCrypt.Net.BCrypt.Verify(request.Password, user.Password);

        //if (!isPasswordValid)
        //{
        //    return DefaultResponse<LoginDto>.Failure("User:PasswordIsWrong");
        //}

        var tokenDto = tokenService.CreateToken(user.Id.ToString(), user.Name, user.RoleTypeKey);

        tokenService.CreateUserTokenLog(user.Id, tokenDto);

        var loginDto = new LoginDto
        {
            Token = tokenDto.Token,
            RefreshToken = tokenDto.RefreshToken,
            User = new LoginUserInfo()
            {
                Email = user.Email,
                Name = user.Name,
                SurName = user.LastName,
                Id = user.Id,
                PhoneNumber = user.PhoneNumber,
                RoleType = user.RoleTypeKey
            },
        };

        return DefaultResponse<LoginDto>.Successful(loginDto);
    }
}