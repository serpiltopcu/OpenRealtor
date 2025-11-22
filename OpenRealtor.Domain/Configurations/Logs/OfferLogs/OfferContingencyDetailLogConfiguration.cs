using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using OpenRealtor.Domain.Configurations.Base;
using OpenRealtor.Domain.Configurations.Log.BaseLog;
using OpenRealtor.Domain.Entities.Logs.OfferLogs;
using OpenRealtor.Domain.Entities.Offers;
using OpenRealtor.Domain.Helpers;

namespace OpenRealtor.Domain.Configurations.Logs.OfferLogs
{
    public class OfferContingencyDetailLogConfiguration(string providerName) : BaseLogEntityConfiguration<OfferContingencyDetailLog>(providerName)
    {
        public override void Configure(EntityTypeBuilder<OfferContingencyDetailLog> builder)
        {
            base.Configure(builder);
            builder.ToTable("_LogOfferContingencyDetails");

            builder.Property(e => e.OfferContingencyDetailId).IsRequired();

            builder.Property(oc => oc.ParameterTypeKey)
                      .IsRequired()
                      .HasColumnType(HelperService.GetColumnType(HelperService.GetStringType(50), providerName));

            builder.Property(oc => oc.ParameterValue)
                        .HasColumnType(HelperService.GetColumnType(HelperService.GetStringType(500), providerName));

            builder.Property(oc => oc.ActionDate)
                        .HasColumnType(HelperService.GetColumnType(HelperService.GetTimestampType(), providerName));

            builder.Property(oc => oc.StatusKey)
          .HasColumnType(HelperService.GetColumnType(HelperService.GetStringType(20), providerName));

        }
    }
}
