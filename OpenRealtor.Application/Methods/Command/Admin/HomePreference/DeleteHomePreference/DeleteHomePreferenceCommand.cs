using MediatR;
using Shared.Dto;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OpenRealtor.Application.Methods.Command.Admin.HomePreference.DeleteHomePreference
{
    public class DeleteHomePreferenceCommand : IRequest<DefaultResponse>
    {
        public long Id { get; set; }
    }
}
