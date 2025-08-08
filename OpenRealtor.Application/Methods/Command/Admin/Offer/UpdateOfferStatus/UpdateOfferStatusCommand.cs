using MediatR;
using Shared.Dto;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OpenRealtor.Application.Methods.Command.Admin.Offer.UpdateOfferStatus
{
    public class UpdateOfferStatusCommand:IRequest<DefaultResponse>
    {
        public long Id { get; set; }
        public string StatusKey { get; set; }
        public string Reason { get; set; }
    }
}
