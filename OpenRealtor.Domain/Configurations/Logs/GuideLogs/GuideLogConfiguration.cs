using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore;
using OpenRealtor.Domain.Entities.Guides;
using OpenRealtor.Domain.Helpers;
using OpenRealtor.Domain.Interfaces;
using OpenRealtor.Domain.Configurations.Base;
using OpenRealtor.Domain.Configurations.Log.BaseLog;
using OpenRealtor.Domain.Entities.Logs.GuideLogs;

namespace OpenRealtor.Domain.Configurations.Log.GuideLogs
{

    public class GuideLogConfiguration(string providerName) : BaseLogDmlEntityConfiguration<GuideLog>(providerName)
    {
        public override void Configure(EntityTypeBuilder<GuideLog> builder)
        {
            base.Configure(builder);

            builder.ToTable("Guides");

            builder.Property(g => g.Title)
            .IsRequired()
            .HasColumnType(HelperService.GetColumnType(HelperService.GetStringType(100), providerName));

            builder.Property(g => g.Description)
                .IsRequired()
                .HasColumnType(HelperService.GetColumnType(HelperService.GetStringType(500), providerName));

            builder.Property(g => g.Order)
                   .IsRequired();
        }
    }
}
