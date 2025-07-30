using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OpenRealtor.Application.Methods.Command.Users.SocialMedia.FacebookLogin
{
    public class FacebookTokenDto
    {
        public FacebookTokenUserInfo User { get; set; }
        public string Token { get; set; }
    }
    public class FacebookTokenUserInfo
    {
        public long Id { get; set; }
        public string Name { get; set; }
        public string Email { get; set; }
        public string PhoneNumber { get; set; }
    }

    public class FacebookTokenResponse
    {
        public string access_token { get; set; }
    }

    public class FacebookLoginResponse
    {
        public string id { get; set; }
        public string name { get; set; }
        public string first_name { get; set; }
        public string last_name { get; set; }
        public string email { get; set; }
    }
}
