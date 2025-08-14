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

    public bool IsAuthentication()
    {

        return _httpContextAccessor.HttpContext?.User?.FindFirst("UserId") != null;
    }


    public long GetUserId()
    {
        long id;
      
            id = _httpContextAccessor.HttpContext?.User?.FindFirst("UserId") != null ? Convert.ToInt64(_httpContextAccessor.HttpContext?.User?.FindFirst("UserId").Value) : 0;
        
        return id;
    }

    public string GetLanguage()
    {
        string id;
        try
        {
            id = _httpContextAccessor.HttpContext.Request.Headers["Accept-Language"].ToString();
        }
        catch
        {
            id = string.Empty;
        }
        return id;
    }

    public string GetClientCode()
    {
        string clientId;
        try
        {
            clientId = _httpContextAccessor.HttpContext?.Request?.Cookies?["client_code"];
        }
        catch
        {
            clientId = string.Empty;
        }
        return clientId;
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

    public string GetToken()
    {
        string tokenFromHeader;
        try
        {
            var handler = new JwtSecurityTokenHandler();
            tokenFromHeader = _httpContextAccessor.HttpContext.Request.Headers["Authorization"].ToString().Replace("Bearer", "").Trim();
            var readToken = handler.ReadJwtToken(tokenFromHeader);
            tokenFromHeader = readToken.RawData;
        }
        catch
        {
            tokenFromHeader = "";

        }
        return tokenFromHeader;
    }

    public string GetBearerToken()
    {
        return $"Bearer {GetToken()}";
    }

}
