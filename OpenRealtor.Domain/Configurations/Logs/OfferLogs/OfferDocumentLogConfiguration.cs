using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using OpenRealtor.Domain.Configurations.Base;
using OpenRealtor.Domain.Entities.Logs.OfferLogs;
using OpenRealtor.Domain.Entities.Offers;
using OpenRealtor.Domain.Helpers;

namespace OpenRealtor.Domain.Configurations.Logs.OfferLogs
{
    public class OfferDocumentLogConfiguration(string providerName) : IEntityTypeConfiguration<OfferDocumentLog>
    {
        public void Configure(EntityTypeBuilder<OfferDocumentLog> builder)
        {
            builder.ToTable("OfferDetails");

            builder.HasKey(e => e.Id);
            builder.HasKey(e => e.OfferId);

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
