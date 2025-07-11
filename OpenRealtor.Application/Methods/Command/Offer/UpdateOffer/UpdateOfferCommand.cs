using MediatR;
using OpenRealtor.Application.Common.Dto;
using Shared.Dto;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OpenRealtor.Application.Methods.Command.Offer.UpdateOffer
{
    public class UpsertOfferCommand : UpsertOfferCommandModel, IRequest<DefaultResponse>
    {
        public long OfferId { get; set; }
    }

}
