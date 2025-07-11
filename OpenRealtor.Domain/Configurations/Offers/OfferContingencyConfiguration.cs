using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using OpenRealtor.Domain.Configurations.Base;
using OpenRealtor.Domain.Entities.Offers;
using OpenRealtor.Domain.Helpers;

namespace OpenRealtor.Domain.Configurations.Offers
{
    public class OfferContingencyConfiguration(string providerName) : BaseEntityConfiguration<OfferContingency>(providerName)
    {
        public override void Configure(EntityTypeBuilder<OfferContingency> builder)
        {
            base.Configure(builder);
            builder.ToTable("OfferContingencies");

            builder.Property(bg => bg.OfferId)
             .IsRequired();

            builder.Property(oc => oc.TypeKey)
                       .IsRequired()
                       .HasColumnType(HelperService.GetColumnType(HelperService.GetStringType(50), providerName));

            builder.Property(oc => oc.IsSelect).IsRequired();

            builder.Property(oc => oc.Address)
           .HasColumnType(HelperService.GetColumnType(HelperService.GetStringType(300), providerName));

            builder.Property(oc => oc.FromDate)
           .HasColumnType(HelperService.GetColumnType(HelperService.GetDatetimeType(), providerName));

            builder.Property(oc => oc.ToDate)
            .HasColumnType(HelperService.GetColumnType(HelperService.GetDatetimeType(), providerName));

            builder.Property(oc => oc.DefectAllowance)
            .HasColumnType(HelperService.GetColumnType(HelperService.GetDecimalType(18,2), providerName));

            builder.Property(oc => oc.IsDefectAllowance);

            builder.Property(oc => oc.StatusKey)
          .HasColumnType(HelperService.GetColumnType(HelperService.GetStringType(20), providerName));

        }
    }
}
