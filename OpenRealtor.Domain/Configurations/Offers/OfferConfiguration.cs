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

        builder.HasOne(bg => bg.Property)
            .WithMany()
            .HasForeignKey(bg => bg.PropertyId)
            .IsRequired();

        builder.HasOne(bg => bg.User)
               .WithMany()
               .HasForeignKey(bg => bg.UserId)
               .IsRequired();

        builder.Property(o => o.PropertyAddress)
           .IsRequired()
             .HasColumnType(HelperService.GetColumnType(HelperService.GetStringType(300), providerName));

        builder.Property(o => o.PropertyUsingType)
        .IsRequired()
          .HasColumnType(HelperService.GetColumnType(HelperService.GetStringType(30), providerName));

        builder.Property(o => o.PurchasePrice)
           .IsRequired()
           .HasColumnType(HelperService.GetColumnType(HelperService.GetDecimalType(18, 2), providerName));

        builder.Property(o => o.OfferValidityDate)
           .HasColumnType(HelperService.GetColumnType(HelperService.GetDatetimeType(), providerName));

        builder.Property(o => o.UseLoan);

        builder.Property(o => o.DownPaymentTypeKey)
       .IsRequired()
         .HasColumnType(HelperService.GetColumnType(HelperService.GetStringType(30), providerName));

        builder.Property(o => o.DownPayment)
       .IsRequired()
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

        builder.Property(o => o.StatusKey)
            .IsRequired()
             .HasColumnType(HelperService.GetColumnType(HelperService.GetStringType(50), providerName));

        builder.Property(o => o.ExpirationDate)
             .HasColumnType(HelperService.GetColumnType(HelperService.GetDatetimeType(), providerName));

        builder.Property(o => o.WillBuyWithSomeoneElse)
            .IsRequired();

    }
}


