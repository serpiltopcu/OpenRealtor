using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using OpenRealtor.Domain.Configurations.Log.BaseLog;
using OpenRealtor.Domain.Entities.Logs.OfferLogs;
using OpenRealtor.Domain.Helpers;

namespace OpenRealtor.Domain.Configurations.Log.OfferLogs
{
    public class OfferContingencyLogConfiguration(string providerName) : BaseLogDmlEntityConfiguration<OfferContingencyLog>(providerName)
    {
        public override void Configure(EntityTypeBuilder<OfferContingencyLog> builder)
        {
            base.Configure(builder);
            builder.ToTable("OfferContingencies");

            builder.Property(bg => bg.OfferId)
             .IsRequired();

            builder.Property(oc => oc.ContingencyTypeKey)
                   .IsRequired()
                   .HasColumnType(HelperService.GetColumnType(HelperService.GetStringType(50), providerName));
        }
    }
}
