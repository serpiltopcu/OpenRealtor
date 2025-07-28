using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using OpenRealtor.Domain.Configurations.Base;
using OpenRealtor.Domain.Entities.Offers;
using OpenRealtor.Domain.Helpers;

namespace OpenRealtor.Domain.Configurations.Offers
{
    public class OfferDocumentConfiguration(string providerName) : BaseEntityConfiguration<OfferDocument>(providerName)
    {
        public override void Configure(EntityTypeBuilder<OfferDocument> builder)
        {
            base.Configure(builder);
            builder.ToTable("OfferDocuments");

            builder.Property(bg => bg.OfferId)
                  .IsRequired();

            builder.Property(bg => bg.UserDocumentId)
                .IsRequired();

            builder.Property(od => od.TypeKey)
                   .IsRequired()
                      .HasColumnType(HelperService.GetColumnType(HelperService.GetStringType(20), providerName));
        }
    }

}
