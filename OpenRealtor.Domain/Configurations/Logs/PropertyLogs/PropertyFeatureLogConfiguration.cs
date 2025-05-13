using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using OpenRealtor.Domain.Configurations.Log.BaseLog;
using OpenRealtor.Domain.Entities.Logs.PropertyLogs;
using OpenRealtor.Domain.Helpers;

namespace OpenRealtor.Domain.Configurations.Logs.PropertyLogs;

public class PropertyFeatureLogConfiguration(string providerName) : BaseLogEntityConfiguration<PropertyFeatureLog>(providerName)
{
    public override void Configure(EntityTypeBuilder<PropertyFeatureLog> builder)
    {
        base.Configure(builder);
        builder.ToTable("PropertyFeatureLogs");

        builder.Property(bg => bg.PropertyId)
              .IsRequired();

        builder.Property(pf => pf.ParameterKey)
               .IsRequired()
                .HasColumnType(HelperService.GetColumnType(HelperService.GetStringType(100), providerName));

        builder.Property(pf => pf.ParameterValue)
                .IsRequired()
                 .HasColumnType(HelperService.GetColumnType(HelperService.GetStringType(250), providerName));
    }
}
