using MediatR;
using Shared.Dto;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OpenRealtor.Application.Methods.Command.Document.AddDocument
{
    public class AddDocumentCommand:IRequest<DefaultResponse<string>>
    {
        public byte[] File { get; set; }
        public string ContentType { get; set; }
        public string TypeKey { get; set; }
        public string FileName { get; set; }
    }
}
