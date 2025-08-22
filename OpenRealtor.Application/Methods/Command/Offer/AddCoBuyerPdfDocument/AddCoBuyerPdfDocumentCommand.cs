using MediatR;
using Shared.Dto;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OpenRealtor.Application.Methods.Command.Offer.AddCoBuyerPdfDocument
{
    public class AddCoBuyerPdfDocumentCommand : IRequest<DefaultResponse>
    {
        public byte[] File { get; set; }
        public string OfferId { get; set; }
        public string TypeKey { get; set; }
    }
}
