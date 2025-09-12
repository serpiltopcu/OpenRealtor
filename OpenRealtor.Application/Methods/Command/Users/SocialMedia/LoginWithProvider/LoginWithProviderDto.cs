using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OpenRealtor.Application.Methods.Command.Users.SocialMedia.LoginWithProvider
{
    public class LoginWithProviderDto
    {
        public LoginWithProviderUserInfo User { get; set; }
        public string Token { get; set; }
        public string RefreshToken { get; set; }
    }
    public class LoginWithProviderUserInfo
    {
        public long Id { get; set; }
        public string Name { get; set; }
        public string SurName { get; set; }
        public string Email { get; set; }
        public string PhoneNumber { get; set; }
        public string RoleType { get; set; }

    }

    public class LoginData
    {
        public string Id { get; set; }
        public string Name { get; set; }
        public string LastName { get; set; }
        public string Email { get; set; }
        public bool EmailVerified { get; set; }

    }

    public class GmailLoginData
    {
        public string Id { get; set; }
        public string GivenName { get; set; }
        public string FamilyName { get; set; }
        public string Email { get; set; }
        public bool EmailVerified { get; set; }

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
