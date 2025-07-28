using Microsoft.Extensions.Configuration;
using Shared.Interfaces;

namespace Shared.Services
{
    public class ConfigSettingService(IConfiguration Configuration) : IConfigSettingService
    {
        public string GetBaseUrl() => Configuration.GetSection("UrlStrings:BaseUrl").Value;
        public string GetSenderEmail() => Configuration.GetSection("EmailInfo:Sender").Value;
        public string GetSenderEmailPassword() => Configuration.GetSection("EmailInfo:Password").Value;
    }
}
