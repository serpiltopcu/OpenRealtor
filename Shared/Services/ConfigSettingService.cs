using Microsoft.Extensions.Configuration;
using Shared.Interfaces;

namespace Shared.Services
{
    public class ConfigSettingService(IConfiguration Configuration) : IConfigSettingService
    {
        public string GetBaseUrl() => Configuration.GetSection("UrlStrings:BaseUrl").Value;
        public string GetSenderEmail() => Configuration.GetSection("EmailInfo:Sender").Value;
        public string GetSenderEmailPassword() => Configuration.GetSection("EmailInfo:Password").Value;
        public string GetFacebookClientId() => Configuration.GetSection("Facebook:ClientId").Value;
        public string GetFacebookClientSecret() => Configuration.GetSection("Facebook:ClientSecret").Value;
        public string GetGoogleSecretId() => Configuration.GetSection("GoogleSecretId").Value;
        public string GetFacebookRedirectUri() => Configuration.GetSection("Facebook:RedirectUri").Value;
        public string GetFirebaseApiKey() => Configuration.GetSection("Firebase:ApiKey").Value;
    }
}
