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

public class PropertiesLogConfiguration(string providerName) : BaseLogEntityConfiguration<PropertiesLog>(providerName)
{
    public override void Configure(EntityTypeBuilder<PropertiesLog> builder)
    {
        base.Configure(builder);
        builder.ToTable("Properties");

        builder.Property(p => p.Title)
               .IsRequired()
                .HasColumnType(HelperService.GetColumnType(HelperService.GetStringType(200), providerName));

        builder.Property(p => p.Description)
            .IsRequired()
            .HasColumnType(HelperService.GetColumnType(HelperService.GetLongStringType(), providerName));

        builder.Property(p => p.Price)
                .HasColumnType(HelperService.GetColumnType(HelperService.GetDecimalType(10, 2), providerName))
               .IsRequired();

        builder.Property(p => p.StatusKey)
               .IsRequired()
                .HasColumnType(HelperService.GetColumnType(HelperService.GetStringType(50), providerName));

        builder.Property(p => p.TypeKey)
               .IsRequired()
                .HasColumnType(HelperService.GetColumnType(HelperService.GetStringType(50), providerName));

        builder.Property(p => p.ListingStatusKey)
               .IsRequired()
                .HasColumnType(HelperService.GetColumnType(HelperService.GetStringType(50), providerName));

        builder.Property(p => p.ListingTypeKey)
               .IsRequired()
                .HasColumnType(HelperService.GetColumnType(HelperService.GetStringType(50), providerName));

    }
}

