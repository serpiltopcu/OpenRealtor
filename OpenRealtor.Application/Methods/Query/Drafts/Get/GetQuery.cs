using MediatR;
using Shared.Dto;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OpenRealtor.Application.Methods.Query.Drafts.Get
{
    public class GetQuery  : IRequest<DefaultResponse<GetDto>>
    {
        public string DraftId { get; set; }
    }
}
