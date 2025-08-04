using MediatR;
using Shared.Dto;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OpenRealtor.Application.Methods.Command.Users.Email.SendConfirmEmail
{
    public class SendConfirmEmailCommand:IRequest<DefaultResponse>
    {
        public string Email { get; set; }
    }
}
