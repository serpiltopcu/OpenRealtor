using MediatR;
using Microsoft.EntityFrameworkCore;
using OpenRealtor.Application.Common.Interfaces;
using OpenRealtor.Domain.Entities.Users;
using OpenRealtor.Domain.Interfaces;
using Shared.Dto;

namespace OpenRealtor.Application.Methods.Command.Users.Register;

public class RegisterCommandHandler(IOpenRealtorContext context, ITokenService tokenService) : IRequestHandler<RegisterCommand, DefaultResponse<RegisterDto>>
{
    public async Task<DefaultResponse<RegisterDto>> Handle(RegisterCommand request, CancellationToken cancellationToken)
    {
        return await Register(request, cancellationToken);
    }

    private async Task<DefaultResponse<RegisterDto>> Register(RegisterCommand request, CancellationToken cancellationToken)
    {
        var user = await context.Users.FirstOrDefaultAsync(x => x.Email == request.Email, cancellationToken);

        if (user != null)
        {
            return DefaultResponse<RegisterDto>.Failure("EmailHasBeenSaved");
        }

        var newUser = new User
        {
            Name = request.Name,
            Email = request.Email,
            Password = BCrypt.Net.BCrypt.HashPassword(request.Password),
            PhoneNumber = request.PhoneNumber,
        };

        await context.Users.AddAsync(newUser, cancellationToken);
        await context.SaveChangesAsync(cancellationToken);


        var tokenDto = tokenService.CreateToken(newUser.Id.ToString(), newUser.Name);

        var registerDto = new RegisterDto
        {
            User = new RegisterUserInfo(){
                Email = request.Email,
                Name    = request.Name,
                 Id = newUser.Id
            },
            Token = tokenDto.Token
        };

        return DefaultResponse<RegisterDto>.Successful(registerDto);
    }
}