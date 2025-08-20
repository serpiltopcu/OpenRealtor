using MediatR;
using OpenRealtor.Application.Methods.Query.Admin.Offer.GetOfferList;
using Shared.Dto;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OpenRealtor.Application.Methods.Query.Admin.HomePreference.GetHomePreferenceList
{
    public class GetHomePreferenceListQuery : IRequest<DefaultResponse<List<GetHomePreferenceListDto>>>
    {
        private string _keyword { get; set; }
        public string Keyword
        {
            get
            {
                if(_keyword!=null)
                return _keyword.Trim().ToLower();

                return _keyword;
            }
            set
            {
                _keyword = value.Trim().ToLower();
            }
        }
        public int Skip { get; set; }
        public int Take { get; set; }
        public string Sort { get; set; }
        public string Type { get; set; }
        public string StatusKey { get; set; }
    }
}
