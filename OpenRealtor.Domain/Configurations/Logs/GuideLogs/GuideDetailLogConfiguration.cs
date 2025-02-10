using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore;
using OpenRealtor.Domain.Entities.Guides;
using OpenRealtor.Domain.Interfaces;
using OpenRealtor.Domain.Configurations.Base;
using OpenRealtor.Domain.Helpers;
using OpenRealtor.Domain.Entities.Logs.GuideLogs;
using OpenRealtor.Domain.Configurations.Log.BaseLog;

namespace OpenRealtor.Domain.Configurations.Log.GuideLogs
{

    public class GuideDetailLogConfiguration(string providerName) : BaseLogDmlEntityConfiguration<GuideDetailLog>(providerName)
    {
        public  override void Configure(EntityTypeBuilder<GuideDetailLog> builder)
        {
            base.Configure(builder);
            builder.ToTable("GuideDetails");

            builder.Property(gd => gd.GuideId).IsRequired();

            builder.Property(gd => gd.Title)
                   .IsRequired()
                   .HasColumnType(HelperService.GetColumnType(HelperService.GetStringType(100), providerName));


            builder.Property(gd => gd.Description)
                .HasColumnType(HelperService.GetColumnType(HelperService.GetLongStringType(), providerName));

            builder.Property(gd => gd.Order)
                   .IsRequired();

            builder.Property(gd => gd.Icon).HasColumnType(HelperService.GetColumnType(HelperService.GetStringType(100), providerName));
        }
    }
}
