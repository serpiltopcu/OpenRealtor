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

        builder.ToTable("_LogOffers");

        builder.Property(o => o.OfferId)
       .IsRequired()
         .HasColumnType(HelperService.GetColumnType(HelperService.GetLongType(), providerName));


        builder.Property(o => o.PropertyAddress)
            .HasColumnType(HelperService.GetColumnType(HelperService.GetStringType(300), providerName));

        builder.Property(o => o.PropertyUsingTypeKey)
            .HasColumnType(HelperService.GetColumnType(HelperService.GetStringType(30), providerName));

        builder.Property(o => o.PurchasePrice)
           .HasColumnType(HelperService.GetColumnType(HelperService.GetDecimalType(18, 2), providerName));

        builder.Property(o => o.OfferValidityDate)
           .HasColumnType(HelperService.GetColumnType(HelperService.GetOnlyDateType(), providerName));

        builder.Property(o => o.OfferValidityTime)
         .HasColumnType(HelperService.GetColumnType(HelperService.GetStringType(30), providerName));

        builder.Property(o => o.PayOptionTypeKey)
            .HasColumnType(HelperService.GetColumnType(HelperService.GetStringType(30), providerName));

        builder.Property(o => o.DownPaymentTypeKey)
            .HasColumnType(HelperService.GetColumnType(HelperService.GetStringType(30), providerName));

        builder.Property(o => o.DownPayment)
            .HasColumnType(HelperService.GetColumnType(HelperService.GetIntType(), providerName));

        builder.Property(o => o.InitialDeposit)
            .HasColumnType(HelperService.GetColumnType(HelperService.GetDecimalType(18, 2), providerName));

        builder.Property(o => o.AdditionalDeposit)
            .HasColumnType(HelperService.GetColumnType(HelperService.GetDecimalType(18, 2), providerName));

        builder.Property(o => o.PSSignDate)
            .HasColumnType(HelperService.GetColumnType(HelperService.GetOnlyDateType(), providerName));

        builder.Property(o => o.ClosingDate)
            .HasColumnType(HelperService.GetColumnType(HelperService.GetOnlyDateType(), providerName));

        builder.Property(o => o.ClosingTime)
            .HasColumnType(HelperService.GetColumnType(HelperService.GetStringType(50), providerName));

        builder.Property(o => o.StatusKey)
            .HasColumnType(HelperService.GetColumnType(HelperService.GetStringType(50), providerName));

        builder.Property(o => o.StatusReason)
       .HasColumnType(HelperService.GetColumnType(HelperService.GetStringType(2000), providerName));

        builder.Property(o => o.IsDraft)
           .IsRequired();

        builder.Property(o => o.BuyerCommissionRate)
        .HasColumnType(HelperService.GetColumnType(HelperService.GetStringType(10), providerName));

        builder.Property(e => e.AcceptedDate)
                  .HasColumnType(HelperService.GetColumnType(HelperService.GetTimestampType(), providerName));
    }
}


