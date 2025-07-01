using MediatR;
using Shared.Dto;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OpenRealtor.Application.Methods.Command.Offer.DeleteOffer
{
    public class DeleteOfferCommand : IRequest<DefaultResponse>
    {
        public string Id { get; set; }
    }
}
