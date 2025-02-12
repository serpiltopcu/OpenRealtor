using MediatR;
using Shared.Dto;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OpenRealtor.Application.Methods.Command.Users.Logout
{
    public class LogoutCommand:IRequest<DefaultResponse>
    {
    }
}
