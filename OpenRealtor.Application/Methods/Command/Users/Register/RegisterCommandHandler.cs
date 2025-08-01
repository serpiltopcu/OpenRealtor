using FluentValidation.Validators;
using MediatR;
using MediatR.Wrappers;
using Microsoft.AspNetCore.Server.HttpSys;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using OpenRealtor.Application.Common.Interfaces;
using OpenRealtor.Domain.Entities.Users;
using OpenRealtor.Domain.Interfaces;
using Shared.Dto;
using Shared.Dto.General;
using Shared.Interfaces;

namespace OpenRealtor.Application.Methods.Command.Users.Register;

public class RegisterCommandHandler(IOpenRealtorContext context, ITokenService tokenService, IMailService mailService, IConfigSettingService configSettingService) : IRequestHandler<RegisterCommand, DefaultResponse<RegisterDto>>
{
    public async Task<DefaultResponse<RegisterDto>> Handle(RegisterCommand request, CancellationToken cancellationToken)
    {
        return await Register(request, cancellationToken);
    }

    private async Task<DefaultResponse<RegisterDto>> Register(RegisterCommand request, CancellationToken cancellationToken)
    {
        var user = await context.Users.FirstOrDefaultAsync(x => x.Email == request.Email, cancellationToken);

        if (user!= null)
        {
            return DefaultResponse<RegisterDto>.Failure("EmailHasBeenSaved");
        }

        using var transaction = await context.Database.BeginTransactionAsync(cancellationToken);
        
        var userFullName = request.Name.Trim().Split(' ', StringSplitOptions.RemoveEmptyEntries);

        var newUser = new User
        {
            Name = userFullName.Length == 1 ? userFullName[0] : string.Join(" ", userFullName.Take(userFullName.Length - 1)),
            LastName = userFullName.Length == 1 ? null : userFullName.Last(),
            Email = request.Email,
            Password = BCrypt.Net.BCrypt.HashPassword(request.Password ??  Guid.NewGuid().ToString()),
            PhoneNumber = request.PhoneNumber,
            IsActive = true
        };

        await context.Users.AddAsync(newUser, cancellationToken);
        await context.SaveChangesAsync(cancellationToken);
        await context.UserLogs.AddAsync(User.AddLog(newUser), cancellationToken);

        if (!request.Email.IsNullOrEmpty())
        {
            string code = Guid.NewGuid().ToString();

            await context.EmailValidations.AddAsync(new EmailValidation()
            {
                IsActive = true,
                Code = code,
                Email = request.Email,
                ExpireDate = DateTime.UtcNow.AddDays(1),
                UserId = newUser.Id,
                DmlDate = DateTime.UtcNow,
                DmlType = DmlTypeModel.Insert,
                DmlUserId = newUser.Id,
                TypeKey = "R"
            }, cancellationToken);

            string template = await mailService.GetConfirmEmailBody(request.Name, code, cancellationToken);
            string subject = mailService.GetSubjectTitle(EmailTypeModel.ConfirmEmail);

            await mailService.SendMail(request.Email, subject, template, null, newUser.Id);
        }

        var tokenDto = tokenService.CreateToken(newUser.Id.ToString(), newUser.Name);

        var registerDto = new RegisterDto
        {
            User = new RegisterUserInfo()
            {
                Email = request.Email,
                Name = request.Name,
                Id = newUser.Id,
                PhoneNumber = request.PhoneNumber
            },
            Token = tokenDto.Token,
            RefreshToken = tokenDto.RefreshToken,
        };

        await context.SaveChangesAsync(cancellationToken);
        await transaction.CommitAsync(cancellationToken);
        return DefaultResponse<RegisterDto>.Successful(registerDto);
    }
}