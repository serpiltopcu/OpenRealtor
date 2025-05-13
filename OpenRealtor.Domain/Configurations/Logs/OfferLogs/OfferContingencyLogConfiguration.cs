using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using OpenRealtor.Domain.Configurations.Base;
using OpenRealtor.Domain.Configurations.Log.BaseLog;
using OpenRealtor.Domain.Entities.Logs.OfferLogs;
using OpenRealtor.Domain.Entities.Offers;
using OpenRealtor.Domain.Helpers;

namespace OpenRealtor.Domain.Configurations.Logs.OfferLogs
{
    public class OfferContingencyLogConfiguration(string providerName) : BaseLogEntityOnlyLogDmlConfiguration<OfferContingencyLog>(providerName)
    {
        public override void Configure(EntityTypeBuilder<OfferContingencyLog> builder)
        {
            base.Configure(builder);
            builder.ToTable("OfferContingencyLogs");
            builder.Property(e => e.OfferId).IsRequired();
            builder.Property(oc => oc.TypeKey)
                       .IsRequired()
                       .HasColumnType(HelperService.GetColumnType(HelperService.GetStringType(50), providerName));

            builder.Property(oc => oc.IsSelect).IsRequired();

            builder.Property(oc => oc.Address)
           .IsRequired()
           .HasColumnType(HelperService.GetColumnType(HelperService.GetStringType(300), providerName));

            builder.Property(oc => oc.FromDate)
           .IsRequired()
           .HasColumnType(HelperService.GetColumnType(HelperService.GetDatetimeType(), providerName));

            builder.Property(oc => oc.ToDate)
        .IsRequired()
        .HasColumnType(HelperService.GetColumnType(HelperService.GetDatetimeType(), providerName));

            builder.Property(oc => oc.DefectAllowance)
          .IsRequired()
          .HasColumnType(HelperService.GetColumnType(HelperService.GetDecimalType(18, 2), providerName));

            builder.Property(oc => oc.IsDefectAllowance).IsRequired();

        }
    }
}
