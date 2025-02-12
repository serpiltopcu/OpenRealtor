using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using OpenRealtor.Domain.Configurations.Log.BaseLog;
using OpenRealtor.Domain.Entities.Logs.OfferLogs;
using OpenRealtor.Domain.Helpers;

namespace OpenRealtor.Domain.Configurations.Log.OfferLogs;

public class OfferLogConfiguration(string providerName) : BaseLogEntityConfiguration<OfferLog>(providerName)
{
    public override void Configure(EntityTypeBuilder<OfferLog> builder)
    {
        base.Configure(builder);

        builder.ToTable("Offers");

        builder.Property(bg => bg.PropertyId)
            .IsRequired();

        builder.Property(bg => bg.UserId)
               .IsRequired();

        builder.Property(o => o.OfferAmount)
            .IsRequired()
            .HasColumnType(HelperService.GetColumnType(HelperService.GetDecimalType(18, 2), providerName));

        builder.Property(o => o.InitialDeposit)
            .IsRequired()
            .HasColumnType(HelperService.GetColumnType(HelperService.GetDecimalType(18, 2), providerName));

        builder.Property(o => o.StatusKey)
            .IsRequired()
             .HasColumnType(HelperService.GetColumnType(HelperService.GetStringType(50), providerName));

        builder.Property(o => o.ClosingDate)
             .HasColumnType(HelperService.GetColumnType(HelperService.GetDatetimeType(), providerName));

        builder.Property(o => o.ExpirationDate)
             .HasColumnType(HelperService.GetColumnType(HelperService.GetDatetimeType(), providerName));

        builder.Property(o => o.DownPaymentTypeKey)
            .IsRequired()
              .HasColumnType(HelperService.GetColumnType(HelperService.GetStringType(50), providerName));

        builder.Property(o => o.DownPayment)
            .IsRequired()
            .HasColumnType(HelperService.GetColumnType(HelperService.GetStringType(50), providerName));
    }
}


