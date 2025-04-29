using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using OpenRealtor.Domain.Configurations.Base;
using OpenRealtor.Domain.Entities.Offers;
using OpenRealtor.Domain.Helpers;

namespace OpenRealtor.Domain.Configurations.Offers
{
    public class OfferContingencyConfiguration(string providerName) : IEntityTypeConfiguration<OfferContingency>
    {
        public void Configure(EntityTypeBuilder<OfferContingency> builder)
        {
            builder.ToTable("OfferContingencies");

            builder.HasKey(e => e.Id);

            builder.HasOne(bg => bg.Offer)
             .WithMany()
             .HasForeignKey(bg => bg.OfferId)
             .IsRequired();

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
          .HasColumnType(HelperService.GetColumnType(HelperService.GetDecimalType(18,2), providerName));

            builder.Property(oc => oc.IsDefectAllowance).IsRequired();

        }
    }
}
