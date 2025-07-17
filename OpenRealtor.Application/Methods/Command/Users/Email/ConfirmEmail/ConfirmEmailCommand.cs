using MediatR;
using Shared.Dto;

namespace OpenRealtor.Application.Methods.Command.Users.Email.ConfirmEmail
{
    public class ConfirmEmailCommand : IRequest<DefaultResponse>
    {
        public string Code { get; set; }
    }
}
