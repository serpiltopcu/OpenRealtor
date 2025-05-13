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
        string GetToken();
        bool IsAuthentication();
    }
}
