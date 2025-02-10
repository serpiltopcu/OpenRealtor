using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using OpenRealtor.Domain.Configurations.Base;
using OpenRealtor.Domain.Configurations.Log.BaseLog;
using OpenRealtor.Domain.Entities.Logs.PropertyLogs;
using OpenRealtor.Domain.Entities.Property;
using OpenRealtor.Domain.Helpers;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OpenRealtor.Domain.Configurations.Logs.PropertyLogs;

public class AgentLogConfiguration(string providerName) : BaseLogEntityConfiguration<AgentLog>(providerName)
{
    public override void Configure(EntityTypeBuilder<AgentLog> builder)
    {
        base.Configure(builder);
        builder.ToTable("Agents");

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
