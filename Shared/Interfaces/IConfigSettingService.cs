namespace Shared.Interfaces
{
    public interface IConfigSettingService
    {
        string GetBaseUrl();
        string GetSenderEmail();
        string GetSenderEmailPassword();
        string GetFacebookClientId();
        string GetFacebookRedirectUri();
        string GetFacebookClientSecret();
        string GetGoogleSecretId();
        string GetFirebaseApiKey();
    }
}
