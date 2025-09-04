using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using OpenRealtor.Domain.Configurations.Base;
using OpenRealtor.Domain.Entities.Offers;
using OpenRealtor.Domain.Helpers;

namespace OpenRealtor.Domain.Configurations.Offers
{
    public class OfferContingencyDetailConfiguration(string providerName) : BaseEntityConfiguration<OfferContingencyDetail>(providerName)
    {
        public override void Configure(EntityTypeBuilder<OfferContingencyDetail> builder)
        {
            base.Configure(builder);
            builder.ToTable("OfferContingencyDetails");

            builder.Property(bg => bg.OfferContingencyId)
                  .IsRequired();

            builder.Property(oc => oc.ParameterTypeKey)
                      .IsRequired()
                      .HasColumnType(HelperService.GetColumnType(HelperService.GetStringType(50), providerName));

            builder.Property(oc => oc.ParameterValue)
                      .HasColumnType(HelperService.GetColumnType(HelperService.GetStringType(500), providerName));

            builder.Property(oc => oc.StatusKey)
                    .HasColumnType(HelperService.GetColumnType(HelperService.GetStringType(20), providerName));

            builder.Property(oc => oc.Order)
                    .HasColumnType(HelperService.GetColumnType(HelperService.GetIntType(), providerName));

            builder.Property(oc => oc.ActionDate)
                    .HasColumnType(HelperService.GetColumnType(HelperService.GetDatetimeType(), providerName));
        }
    }

}
