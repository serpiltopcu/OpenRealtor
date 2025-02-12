using MediatR;
using Shared.Dto;

namespace OpenRealtor.Application.Methods.Command.Users.Logout
{
    public class LogoutCommand : IRequest<DefaultResponse>
    {
    }
}
