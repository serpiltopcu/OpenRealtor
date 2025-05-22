using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using OpenRealtor.Domain.Configurations.Base;
using OpenRealtor.Domain.Configurations.Log.BaseLog;
using OpenRealtor.Domain.Entities.Logs.OfferLogs;
using OpenRealtor.Domain.Entities.Offers;
using OpenRealtor.Domain.Helpers;

namespace OpenRealtor.Domain.Configurations.Logs.OfferLogs;

public class OfferLogConfiguration(string providerName) : BaseLogEntityConfiguration<OfferLog>(providerName)
{
    public override void Configure(EntityTypeBuilder<OfferLog> builder)
    {
        base.Configure(builder);

        builder.ToTable("OfferLogs");

        builder.Property(o => o.OfferId)
       .IsRequired()
         .HasColumnType(HelperService.GetColumnType(HelperService.GetIntType(), providerName));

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


