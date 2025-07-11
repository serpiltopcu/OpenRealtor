using MediatR;
using Shared.Dto;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OpenRealtor.Application.Methods.Command.Document.UpdateDocumentName
{
    public class UpdateDocumentNameCommand : IRequest<DefaultResponse>
    {
        public string DocumentId { get; set; }
        public string FileName { get; set; }
    }
}
