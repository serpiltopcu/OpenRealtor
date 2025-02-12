using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Shared.Dto.General
{
    public class TokenDto
    {
        public string Token { get; set; }
        public string TokenCode { get; set; }
        public DateTime TokenExpiration { get; set; }
    }
}
