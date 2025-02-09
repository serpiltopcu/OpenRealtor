using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.Extensions.Configuration;
using Shared.Interfaces;

namespace Shared.Services
{
    public class ConfigSettingService(IConfiguration Configuration) : IConfigSettingService
    {

        public string GetBaseUrl() => Configuration.GetSection("UrlStrings:BaseUrl").Value;
    }
}
