using MediatR;
using OpenRealtor.Application.Methods.Command.Users.Login;
using Shared.Dto;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OpenRealtor.Application.Methods.Command.Users.Email.LoginWithProvider
{
    public class LoginWithProviderCommand : IRequest<DefaultResponse<LoginWithProviderDto>>
    {
        public string IdToken { get; set; }
        public string ProviderTypeKey { get; set; }
    }
}
