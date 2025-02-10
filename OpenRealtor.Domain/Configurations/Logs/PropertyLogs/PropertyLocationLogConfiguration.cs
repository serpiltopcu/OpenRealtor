using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using OpenRealtor.Domain.Configurations.Base;
using OpenRealtor.Domain.Configurations.Log.BaseLog;
using OpenRealtor.Domain.Entities.Logs.PropertyLogs;
using OpenRealtor.Domain.Entities.Property;
using OpenRealtor.Domain.Helpers;
using OpenRealtor.Domain.Interfaces;

namespace OpenRealtor.Domain.Configurations.Logs.PropertyLogs;

public class PropertyLocationLogConfiguration(string providerName) : BaseLogDmlEntityConfiguration<PropertyLocationLog>(providerName)
{
    public override void Configure(EntityTypeBuilder<PropertyLocationLog> builder)
    {
        base.Configure(builder);

        builder.ToTable("PropertyLocations");

         
        builder.Property(bg => bg.PropertyId)
              .IsRequired();

        builder.Property(pl => pl.Lat)
               .IsRequired()
                   .HasColumnType(HelperService.GetColumnType(HelperService.GetDecimalType(10, 7), providerName));

        builder.Property(pl => pl.Lng)
               .IsRequired()
                .HasColumnType(HelperService.GetColumnType(HelperService.GetDecimalType(10, 7), providerName));

        builder.Property(pl => pl.Country)
               .IsRequired()
                .HasColumnType(HelperService.GetColumnType(HelperService.GetStringType(100), providerName));

        builder.Property(pl => pl.City)
               .IsRequired()
                .HasColumnType(HelperService.GetColumnType(HelperService.GetStringType(100), providerName));
    }
}

