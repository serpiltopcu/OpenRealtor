using Shared.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OpenRealtor.Test
{
    public class FakeCurrentUserService : ICurrentUserService
    {
        public long UserId => 17; // Test user id

        public string GetBearerToken()
        {
            return string.Empty;
        }

        public string GetClientCode()
        {
            return string.Empty;
        }

        public string GetFullName()
        {
            return string.Empty;
        }

        public string GetIpAddress()
        {
            return string.Empty;
        }

        public string GetJwtClaimItem(string claimKey)
        {
            switch (claimKey)
            {
                case "userId":
                    return "1";
                default:
                    return "";
            }
        }

        public string GetLanguage()
        {
            return string.Empty;
        }

        public string GetNameOrder()
        {
            return string.Empty;
        }

        public string GetToken()
        {
            return string.Empty;
        }

        public long GetUserId()
        {
            return UserId;
        }

        public bool IsAuthentication()
        {
            return true;
        }
    }
}