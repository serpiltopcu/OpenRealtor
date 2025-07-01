using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using OpenRealtor.Domain.Configurations.Base;
using OpenRealtor.Domain.Entities.Offers;
using OpenRealtor.Domain.Helpers;

namespace OpenRealtor.Domain.Configurations.Offers;

public class OfferConfiguration(string providerName) : BaseEntityConfiguration<Offer>(providerName)
{
    public override void Configure(EntityTypeBuilder<Offer> builder)
    {
        base.Configure(builder);

        builder.ToTable("Offers");

        builder.Property(bg => bg.PropertyId);

        builder.Property(o => o.PropertyAddress)
            .IsRequired()
            .HasColumnType(HelperService.GetColumnType(HelperService.GetStringType(300), providerName));

        builder.Property(o => o.PropertyUsingTypeKey)
            .IsRequired()
            .HasColumnType(HelperService.GetColumnType(HelperService.GetStringType(30), providerName));

        builder.Property(o => o.PurchasePrice)
           .IsRequired()
           .HasColumnType(HelperService.GetColumnType(HelperService.GetDecimalType(18, 2), providerName));

        builder.Property(o => o.OfferValidityDate)
            .IsRequired()
           .HasColumnType(HelperService.GetColumnType(HelperService.GetDatetimeType(), providerName));

        builder.Property(o => o.OfferValidityTime).IsRequired()
         .HasColumnType(HelperService.GetColumnType(HelperService.GetStringType(30), providerName));

        builder.Property(o => o.PayOptionTypeKey).IsRequired()
            .HasColumnType(HelperService.GetColumnType(HelperService.GetStringType(30), providerName));

        builder.Property(o => o.DownPaymentTypeKey)
            .IsRequired()
            .HasColumnType(HelperService.GetColumnType(HelperService.GetStringType(30), providerName));

        builder.Property(o => o.DownPayment)
            .HasColumnType(HelperService.GetColumnType(HelperService.GetIntType(), providerName));

        builder.Property(o => o.InitialDeposit)
            .IsRequired()
            .HasColumnType(HelperService.GetColumnType(HelperService.GetDecimalType(18, 2), providerName));

        builder.Property(o => o.AdditionalDeposit)
            .IsRequired()
            .HasColumnType(HelperService.GetColumnType(HelperService.GetDecimalType(18, 2), providerName));

        builder.Property(o => o.PSSignDate)
            .HasColumnType(HelperService.GetColumnType(HelperService.GetDatetimeType(), providerName));

        builder.Property(o => o.ClosingDate)
            .HasColumnType(HelperService.GetColumnType(HelperService.GetDatetimeType(), providerName));

        builder.Property(o => o.ClosingTime)
            .IsRequired()
            .HasColumnType(HelperService.GetColumnType(HelperService.GetStringType(50), providerName));

        builder.Property(o => o.StatusKey)
            .IsRequired()
            .HasColumnType(HelperService.GetColumnType(HelperService.GetStringType(50), providerName));

    }
}


