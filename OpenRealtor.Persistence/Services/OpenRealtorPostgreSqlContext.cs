using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata;
using OpenRealtor.Domain.Configurations.Definitions;
using OpenRealtor.Domain.Configurations.General;
using OpenRealtor.Domain.Configurations.HomeSearchPreferences;
using OpenRealtor.Domain.Configurations.Logs.HomeSearchPreferenceLogs;
using OpenRealtor.Domain.Configurations.Logs.OfferLogs;
using OpenRealtor.Domain.Configurations.Logs.UserLogs;
using OpenRealtor.Domain.Configurations.Messages;
using OpenRealtor.Domain.Configurations.Offers;
using OpenRealtor.Domain.Configurations.Users;
using OpenRealtor.Domain.Entities.Definitions;
using OpenRealtor.Domain.Entities.General;
using OpenRealtor.Domain.Entities.HomeSearchPreferences;
using OpenRealtor.Domain.Entities.Logs.HomeSearchPreferenceLogs;
using OpenRealtor.Domain.Entities.Logs.OfferLogs;
using OpenRealtor.Domain.Entities.Logs.UserLogss;
using OpenRealtor.Domain.Entities.Messages;
using OpenRealtor.Domain.Entities.Offers;
using OpenRealtor.Domain.Entities.Users;
using OpenRealtor.Domain.Interfaces;

namespace OpenRealtor.Persistence.Services
{
    public class OpenRealtorPostgreSqlContext : OpenRealtorContext
    {
        public OpenRealtorPostgreSqlContext(DbContextOptions<OpenRealtorContext> options) : base(options)
        {

        }
    }
}
