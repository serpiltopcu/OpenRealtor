using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore;
using OpenRealtor.Domain.Entities.Property;
using OpenRealtor.Domain.Helpers;
using OpenRealtor.Domain.Interfaces;
using OpenRealtor.Domain.Configurations.Base;
using OpenRealtor.Domain.Configurations.Log.BaseLog;
using OpenRealtor.Domain.Entities.Logs.PropertyLogs;

namespace OpenRealtor.Domain.Configurations.Logs.PropertyLogs;

public class PropertyAddressLogConfiguration(string providerName) : BaseLogEntityConfiguration<PropertyAddressLog>(providerName)
{
    public override void Configure(EntityTypeBuilder<PropertyAddressLog> builder)
    {
        base.Configure(builder);
        builder.ToTable("PropertyAddresses");


        builder.Property(bg => bg.PropertyId)
              .IsRequired();

        builder.Property(pa => pa.Address)
                .IsRequired()
                .HasColumnType(HelperService.GetColumnType(HelperService.GetStringType(500), providerName));

        builder.Property(pa => pa.City)
               .IsRequired()
                .HasColumnType(HelperService.GetColumnType(HelperService.GetStringType(100), providerName));

        builder.Property(pa => pa.State)
               .IsRequired().HasColumnType(HelperService.GetColumnType(HelperService.GetStringType(100), providerName));

        builder.Property(pa => pa.ZipCode)
               .IsRequired().HasColumnType(HelperService.GetColumnType(HelperService.GetStringType(20), providerName));

        builder.Property(pa => pa.Country)
               .IsRequired().HasColumnType(HelperService.GetColumnType(HelperService.GetStringType(100), providerName));
    }
}
