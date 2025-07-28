using MediatR;
using Shared.Dto;

namespace OpenRealtor.Application.Methods.Command.Users.Register
{
    public class RegisterCommand : IRequest<DefaultResponse<RegisterDto>>
    {
        public string Name { get; set; }
        public string Email { get; set; }
        public string Password { get; set; }
        public string PhoneNumber { get; set; }
        public string RegisterTypeKey { get; set; }
    }
}
