using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using OpenRealtor.Domain.Configurations.Log.BaseLog;
using OpenRealtor.Domain.Entities.Logs.PropertyLogs;
using OpenRealtor.Domain.Helpers;

namespace OpenRealtor.Domain.Configurations.Logs.PropertyLogs;

public class AgentLogConfiguration(string providerName) : BaseLogEntityConfiguration<AgentLog>(providerName)
{
    public override void Configure(EntityTypeBuilder<AgentLog> builder)
    {
        base.Configure(builder);
        builder.ToTable("AgentLogs");

        builder.Property(p => p.Name)
               .IsRequired()
                .HasColumnType(HelperService.GetColumnType(HelperService.GetStringType(200), providerName));

        builder.Property(p => p.OfficeName)
            .IsRequired()
            .HasColumnType(HelperService.GetColumnType(HelperService.GetStringType(200), providerName));

        builder.Property(p => p.Email)
              .IsRequired()
               .HasColumnType(HelperService.GetColumnType(HelperService.GetStringType(200), providerName));

        builder.Property(p => p.Phone)
              .IsRequired()
               .HasColumnType(HelperService.GetColumnType(HelperService.GetStringType(50), providerName));

        builder.Property(p => p.MlsId)
            .IsRequired()
            .HasColumnType(HelperService.GetColumnType(HelperService.GetStringType(50), providerName));
    }
}
