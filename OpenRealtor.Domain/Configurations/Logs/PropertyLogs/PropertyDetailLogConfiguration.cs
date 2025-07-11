using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using OpenRealtor.Domain.Configurations.Log.BaseLog;
using OpenRealtor.Domain.Entities.Logs.PropertyLogs;
using OpenRealtor.Domain.Helpers;

namespace OpenRealtor.Domain.Configurations.Logs.PropertyLogs;

public class PropertyDetailLogConfiguration(string providerName) : BaseLogEntityConfiguration<PropertyDetailLog>(providerName)
{
    public override void Configure(EntityTypeBuilder<PropertyDetailLog> builder)
    {
        base.Configure(builder);
        builder.ToTable("LogPropertyDetails");


        builder.Property(bg => bg.PropertyId)
               .IsRequired();


        builder.Property(pd => pd.TotalBedrooms)
               .IsRequired();

        builder.Property(pd => pd.TotalFullBathrooms)
               .IsRequired();


        builder.Property(pd => pd.TotalHalfBathrooms)
               .IsRequired();

        builder.Property(pd => pd.LotSize)
               .IsRequired()
                .HasColumnType(HelperService.GetColumnType(HelperService.GetDecimalType(10, 2), providerName));

        builder.Property(pd => pd.SquareSize)
               .IsRequired()
                     .HasColumnType(HelperService.GetColumnType(HelperService.GetDecimalType(10, 2), providerName));
    }
}
