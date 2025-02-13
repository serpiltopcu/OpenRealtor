using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OpenRealtor.Application.Methods.Query.Properties.GetList
{
    public class GetListQuery : IRequest<GetListDto>
    {
        public int BathroomCount { get; set; }
        public int HalfBathroomCount { get; set; }
        public int BedroomCount { get; set; }
    }
}
