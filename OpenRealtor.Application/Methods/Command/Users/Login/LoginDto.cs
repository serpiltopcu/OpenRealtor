using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OpenRealtor.Application.Methods.Command.Users.Login
{
    public class LoginDto
    {
        public long UserId { get; set; }
        public string Name { get; set; }
        public string Token { get; set; }
    }
}
