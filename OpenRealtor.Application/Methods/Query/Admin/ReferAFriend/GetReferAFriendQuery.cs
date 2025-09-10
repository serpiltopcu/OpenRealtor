using MediatR;
using Shared.Dto;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OpenRealtor.Application.Methods.Query.Admin.ReferAFriend
{
    public class GetReferAFriendQuery:IRequest<DefaultResponse<List<GetReferAFriendDto>>>
    {
    }
}
