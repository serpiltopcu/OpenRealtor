using MediatR;
using Shared.Dto;

namespace OpenRealtor.Application.Methods.Command.Users.Login
{
    public class LoginCommand : IRequest<DefaultResponse<LoginDto>>
    {
        public string Email { get; set; }
        public string Password { get; set; }
        public string RegisterTypeKey { get; set; }
        public string Name { get; set; }
    }
}
