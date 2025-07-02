using MediatR;
using Shared.Dto;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OpenRealtor.Application.Methods.Command.Drafts.AddDraft
{
    public class AddDraftCommand : IRequest<DefaultResponse<string>>
    {
        public string DraftId { get; set; }
        public int CurrentStep { get; set; }
        public string JsonData { get; set; }
    }
}
