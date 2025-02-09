using System.IdentityModel.Tokens.Jwt;
using Microsoft.AspNetCore.Http;
using Shared.Interfaces;

namespace Shared.Services;

public class CurrentUserService : ICurrentUserService
{
    private readonly IHttpContextAccessor _httpContextAccessor;
    public CurrentUserService(IHttpContextAccessor httpContextAccessor)
    {
        _httpContextAccessor = httpContextAccessor;
    }
    public string GetJwtClaimItem(string claimKey)
    {
        string claimValue;
        try
        {
            var handler = new JwtSecurityTokenHandler();
            var tokenFromHeader = _httpContextAccessor.HttpContext.Request.Headers["Authorization"].ToString().Replace("Bearer", "").Trim();
            var readToken = handler.ReadJwtToken(tokenFromHeader);
            var claims = readToken.Payload;
            claimValue = claims[claimKey].ToString();
        }
        catch
        {
            claimValue = string.Empty;
        }
        return claimValue;
    }

    public string GetIpAddress()
    {
        string ip;
        try
        {
            ip = _httpContextAccessor.HttpContext.Request.Headers["X-Forwarded-For-X"];
        }
        catch
        {
            ip = string.Empty;
        }
        return ip;
    }
    public long GetUserId()
    {
        long id;
        try
        {
            id = Convert.ToInt64(_httpContextAccessor.HttpContext?.User?.FindFirst("UserId")) == 0 ? 1 : Convert.ToInt64(_httpContextAccessor.HttpContext?.User?.FindFirst("UserId"));
        }
        catch
        {
            id = 1;
        }
        return id;
    }
    public int GetFacilityId()
    {
        int id;
        try
        {
            id = Convert.ToInt32(_httpContextAccessor.HttpContext?.User?.FindFirst("FacilityId"));
        }
        catch
        {
            id = 1;
        }

        return id;
    }

    public int? GetLangId()
    {
        int? id;
        try
        {
            id = Convert.ToInt32(_httpContextAccessor.HttpContext?.Request.Cookies["langIdCp"]);
            if (id == 0)
                id = 1;
        }
        catch
        {
            id = 1;
        }

        return id;
    }


    public string GetFullName()
    {
        string fullName = _httpContextAccessor.HttpContext?.Request.Cookies["NameSurname"];
      
        return fullName;
    }

    public string GetNameOrder()
    {
        string name_order = _httpContextAccessor.HttpContext?.Request.Cookies["name_order"];

        return name_order;
    }

    public string GetBearerToken()
    {
        string tokenFromHeader;
        try
        {
            var handler = new JwtSecurityTokenHandler();
            tokenFromHeader = _httpContextAccessor.HttpContext.Request.Headers["Authorization"].ToString().Replace("Bearer", "").Trim();
            var readToken = handler.ReadJwtToken(tokenFromHeader);
            tokenFromHeader = "Bearer " + readToken.RawData;
        }
        catch
        {
            tokenFromHeader = "";

        }
        return tokenFromHeader;
    }

}
