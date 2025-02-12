using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OpenRealtor.Application.Methods.Command.Users.Register
{
    public class RegisterDto
    {
        public long UserId { get; set; }
        public string Token { get; set; }
    }
}
