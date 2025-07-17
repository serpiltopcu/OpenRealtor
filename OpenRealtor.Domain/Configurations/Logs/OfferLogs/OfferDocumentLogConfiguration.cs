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
    public class OfferDocumentLogConfiguration(string providerName) : BaseLogEntityConfiguration<OfferDocumentLog>(providerName)
    {
        public override void Configure(EntityTypeBuilder<OfferDocumentLog> builder)
        {
            base.Configure(builder);

            builder.ToTable("_LogOfferDocuments");

            builder.Property(e => e.OfferDocumentId).IsRequired();
            builder.Property(e => e.OfferId).IsRequired();
            builder.Property(e => e.UserDocumentId).IsRequired();
            builder.Property(od => od.TypeKey)
                                  .HasColumnType(HelperService.GetColumnType(HelperService.GetStringType(20), providerName));
        }
    }

}
