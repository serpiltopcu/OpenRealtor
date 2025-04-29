using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using OpenRealtor.Domain.Configurations.Base;
using OpenRealtor.Domain.Entities.Offers;
using OpenRealtor.Domain.Helpers;

namespace OpenRealtor.Domain.Configurations.Offers
{
    public class OfferDocumentConfiguration(string providerName) : IEntityTypeConfiguration<OfferDocument>
    {
        public void Configure(EntityTypeBuilder<OfferDocument> builder)
        {
            builder.ToTable("OfferDocuments");

            builder.HasOne(bg => bg.Offer)
                  .WithMany()
                  .HasForeignKey(bg => bg.OfferId)
                  .IsRequired();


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
