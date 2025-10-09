using MediatR;
using Microsoft.AspNetCore.Http;
using Shared.Dto;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OpenRealtor.Application.Methods.Command.Offer.AddOfferPdfDocumentFromForm
{
    public class AddOfferPdfDocumentFromFormCommand : IRequest<DefaultResponse>
    {
        public IFormFile File { get; set; }
        public string OfferId { get; set; }
        public string TypeKey { get; set; }
    }
}
