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

            builder.ToTable("OfferDocumentLog");

            builder.Property(e => e.OfferId).IsRequired();
            builder.Property(e => e.DocumentId).IsRequired();
            builder.Property(od => od.TypeKey)
                               .IsRequired()
                                  .HasColumnType(HelperService.GetColumnType(HelperService.GetStringType(20), providerName));
        }
    }

}
