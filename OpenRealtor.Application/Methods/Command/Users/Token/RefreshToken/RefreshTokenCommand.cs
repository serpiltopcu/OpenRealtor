using MediatR;
using Shared.Dto;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OpenRealtor.Application.Methods.Command.Users.Token.RefreshToken
{
    public class RefreshTokenCommand : IRequest<DefaultResponse<RefreshTokenDto>>
    {
        public string RefreshToken { get; set; }
    }
}
