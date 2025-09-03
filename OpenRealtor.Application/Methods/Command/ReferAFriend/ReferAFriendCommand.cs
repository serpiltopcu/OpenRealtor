using MediatR;
using Shared.Dto;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OpenRealtor.Application.Methods.Command.ReferAFriend
{
    public class ReferAFriendCommand:IRequest<DefaultResponse>
    {
        public string YourName { get; set; }
        public string YourEmail { get; set; }
        public string TheirName{ get; set; }
        public string TheirEmail { get; set; }
    }
}
