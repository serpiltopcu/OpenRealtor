using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore;
using OpenRealtor.Domain.Entities.Property;
using OpenRealtor.Domain.Interfaces;
using OpenRealtor.Domain.Configurations.Base;
using OpenRealtor.Domain.Helpers;
using OpenRealtor.Domain.Configurations.Log.BaseLog;
using OpenRealtor.Domain.Entities.Logs.PropertyLogs;

namespace OpenRealtor.Domain.Configurations.Logs.PropertyLogs;

public class PropertyDetailLogConfiguration(string providerName) : BaseLogEntityConfiguration<PropertyDetailLog>(providerName)
{
    public override void Configure(EntityTypeBuilder<PropertyDetailLog> builder)
    {
        base.Configure(builder);
        builder.ToTable("PropertyDetails");

        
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
