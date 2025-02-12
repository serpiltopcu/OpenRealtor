using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Shared.Interfaces
{
    public interface ICurrentUserService
    {
        string GetBearerToken();
        string GetJwtClaimItem(string claimKey);
        string GetIpAddress();
        long GetUserId();
        string GetLanguage();
        string GetFullName();
        string GetNameOrder();
        string GetClientCode();
    }
}
