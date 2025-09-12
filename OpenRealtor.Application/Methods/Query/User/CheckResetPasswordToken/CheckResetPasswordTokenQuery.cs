using MediatR;
using Shared.Dto;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OpenRealtor.Application.Methods.Query.User.CheckResetPasswordToken
{
    public class CheckResetPasswordTokenQuery:IRequest<DefaultResponse>
    {
        public string Token { get; set; }
    }
}
