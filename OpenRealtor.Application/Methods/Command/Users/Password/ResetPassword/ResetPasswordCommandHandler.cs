using MediatR;
using Microsoft.EntityFrameworkCore;
using OpenRealtor.Application.Methods.Command.Users.Password.ResetPassword;
using OpenRealtor.Domain.Interfaces;
using Shared.Dto;
using Shared.Dto.General;
using Shared.Interfaces;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OpenRealtor.Application.Methods.Command.Users.Password.ResetPassword
{
    internal class ResetPasswordCommandHandler(IOpenRealtorContext context, IMailService mailService) : IRequestHandler<ResetPasswordCommand, DefaultResponse>
    {
        public async Task<DefaultResponse> Handle(ResetPasswordCommand request, CancellationToken cancellationToken)
        {
            return await ResetPassword(request, cancellationToken);
        }

        private async Task<DefaultResponse> ResetPassword(ResetPasswordCommand request, CancellationToken cancellationToken)
        {
            var checkToken = await context.EmailValidations.FirstOrDefaultAsync(x => x.Code == request.Token && !x.IsUsed && x.ExpireDate >= DateTime.Now, cancellationToken);

            if (checkToken == null)
            {
                return DefaultResponse.Failure("User:TokenIsNotValid");
            }
            using var transaction = await context.Database.BeginTransactionAsync(cancellationToken);
            var checkUser = await context.Users.FirstOrDefaultAsync(x => x.Email == checkToken.Email, cancellationToken);

            if (checkUser != null)
            {
                checkUser.Password = BCrypt.Net.BCrypt.HashPassword(request.Password);
                checkUser.DmlDate = DateTime.UtcNow;
                checkUser.DmlType = DmlTypeModel.ResetPassword;
                checkUser.DmlUserId = checkUser.Id;

                await context.UserLogs.AddAsync(Domain.Entities.Users.User.AddLog(checkUser), cancellationToken);
            }

            checkToken.IsUsed = true;
            checkToken.DmlDate = DateTime.UtcNow;
            checkToken.DmlType = DmlTypeModel.Update;
            checkToken.DmlUserId = checkUser.Id;

            await context.SaveChangesAsync(cancellationToken);
            await transaction.CommitAsync(cancellationToken);

            return DefaultResponse.Successful();
        }
    }
}
