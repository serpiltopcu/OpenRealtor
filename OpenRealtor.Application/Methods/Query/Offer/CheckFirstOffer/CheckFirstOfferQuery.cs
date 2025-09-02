using MediatR;
using Shared.Dto;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OpenRealtor.Application.Methods.Query.Offer.CheckFirstOffer
{
    public class CheckFirstOfferQuery:IRequest<DefaultResponse<bool>>
    {
    }
}
