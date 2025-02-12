using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using OpenRealtor.Domain.Configurations.Base;
using OpenRealtor.Domain.Entities.Offers;
using OpenRealtor.Domain.Helpers;

namespace OpenRealtor.Domain.Configurations.Offers
{
    public class OfferContingencyConfiguration(string providerName) : BaseDmlEntityConfiguration<OfferContingency>(providerName)
    {
        public override void Configure(EntityTypeBuilder<OfferContingency> builder)
        {
            base.Configure(builder);
            builder.ToTable("OfferContingencies");

            builder.HasOne(bg => bg.Offer)
             .WithMany()
             .HasForeignKey(bg => bg.OfferId)
             .IsRequired();

            builder.Property(oc => oc.ContingencyTypeKey)
                   .IsRequired()
                   .HasColumnType(HelperService.GetColumnType(HelperService.GetStringType(50), providerName));
        }
    }
}
