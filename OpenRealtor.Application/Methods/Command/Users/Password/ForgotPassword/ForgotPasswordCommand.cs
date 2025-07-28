using MediatR;
using Shared.Dto;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OpenRealtor.Application.Methods.Command.Users.Password.ForgotPassword
{
    public class ForgotPasswordCommand:IRequest<DefaultResponse>
    {
        public string Email { get; set; }
        public string PhoneNumber { get; set; }
        public string Type{ get; set; }
    }
}
