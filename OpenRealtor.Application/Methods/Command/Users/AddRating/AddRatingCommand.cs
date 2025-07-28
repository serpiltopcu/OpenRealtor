using MediatR;
using Shared.Dto;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OpenRealtor.Application.Methods.Command.Users.AddRating
{
    public class AddRatingCommand : IRequest<DefaultResponse>
    {
        public int Rating { get; set; }
        public string Comment { get; set; }
    }
}
