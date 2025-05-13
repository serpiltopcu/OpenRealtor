using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using OpenRealtor.Domain.Configurations.Base;
using OpenRealtor.Domain.Configurations.Log.BaseLog;
using OpenRealtor.Domain.Entities.Logs.OfferLogs;
using OpenRealtor.Domain.Entities.Logs.PropertyLogs;
using OpenRealtor.Domain.Entities.Offers;
using OpenRealtor.Domain.Helpers;

namespace OpenRealtor.Domain.Configurations.Logs.OfferLogs
{
    public class OfferDocumentLogConfiguration(string providerName) : BaseLogEntityOnlyLogDmlConfiguration<OfferDocumentLog>(providerName)
    {
        public override void Configure(EntityTypeBuilder<OfferDocumentLog> builder)
        {
            base.Configure(builder);

            builder.ToTable("OfferDocumentLog");

            builder.Property(e => e.OfferId).IsRequired();

            builder.Property(od => od.File)
                       .IsRequired()
                         .HasColumnType(HelperService.GetColumnType(HelperService.GetVarBinaryType(), providerName));

            builder.Property(od => od.ContentType)
                   .IsRequired()
                      .HasColumnType(HelperService.GetColumnType(HelperService.GetStringType(20), providerName));

            builder.Property(od => od.FileName)
                   .IsRequired()
                      .HasColumnType(HelperService.GetColumnType(HelperService.GetStringType(200), providerName));

            builder.Property(od => od.DocumentTypeKey)
                   .HasColumnType(HelperService.GetColumnType(HelperService.GetStringType(20), providerName));

            builder.Property(oc => oc.IsActive).HasDefaultValue(true);
        }
    }

}
