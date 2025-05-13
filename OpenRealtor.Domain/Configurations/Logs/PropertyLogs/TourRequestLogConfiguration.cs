using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using OpenRealtor.Domain.Configurations.Log.BaseLog;
using OpenRealtor.Domain.Entities.Logs.PropertyLogs;
using OpenRealtor.Domain.Helpers;

namespace OpenRealtor.Domain.Configurations.Logs.PropertyLogs;

public class TourRequestLogConfiguration(string providerName) : BaseLogDmlEntityConfiguration<TourRequestLog>(providerName)
{
    public override void Configure(EntityTypeBuilder<TourRequestLog> builder)
    {
        base.Configure(builder);
        builder.ToTable("TourRequestLogs");


        builder.Property(bg => bg.PropertyId)
              .IsRequired();

        builder.Property(bg => bg.UserId)
               .IsRequired();

        builder.Property(tr => tr.RequestDate)
              .IsRequired()
                  .HasColumnType(HelperService.GetColumnType(HelperService.GetDatetimeType(), providerName)); ;

        builder.Property(tr => tr.StatusKey)
               .IsRequired()
                .HasColumnType(HelperService.GetColumnType(HelperService.GetStringType(50), providerName));

        builder.Property(tr => tr.Note)
            .HasColumnType(HelperService.GetColumnType(HelperService.GetStringType(2000), providerName));
    }
}
