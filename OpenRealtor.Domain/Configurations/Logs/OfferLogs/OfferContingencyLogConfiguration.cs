using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using OpenRealtor.Domain.Configurations.Base;
using OpenRealtor.Domain.Configurations.Log.BaseLog;
using OpenRealtor.Domain.Entities.Logs.OfferLogs;
using OpenRealtor.Domain.Entities.Offers;
using OpenRealtor.Domain.Helpers;

namespace OpenRealtor.Domain.Configurations.Logs.OfferLogs
{
    public class OfferContingencyLogConfiguration(string providerName) : BaseLogEntityConfiguration<OfferContingencyLog>(providerName)
    {
        public override void Configure(EntityTypeBuilder<OfferContingencyLog> builder)
        {
            base.Configure(builder);
            builder.ToTable("_LogOfferContingencys");

            builder.Property(e => e.OfferContingencyId).IsRequired();
            builder.Property(e => e.OfferId).IsRequired();

            builder.Property(oc => oc.TypeKey)
                       .HasColumnType(HelperService.GetColumnType(HelperService.GetStringType(50), providerName));

            builder.Property(oc => oc.IsSelect);

        }
    }
}
