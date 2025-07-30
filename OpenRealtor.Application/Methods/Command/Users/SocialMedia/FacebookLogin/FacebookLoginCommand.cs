using MediatR;
using Shared.Dto;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OpenRealtor.Application.Methods.Command.Users.SocialMedia.FacebookLogin
{
    public class FacebookLoginCommand:IRequest<DefaultResponse<FacebookTokenDto>>
    {
        public string Code { get; set; }
    }

   

}
