using MediatR;
using Shared.Dto;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OpenRealtor.Application.Methods.Command.Users.Password.ResetPassword
{
    public class ResetPasswordCommand :IRequest<DefaultResponse>
    {
        public string Token { get; set; }
        public string Password { get; set; }
    }
}
