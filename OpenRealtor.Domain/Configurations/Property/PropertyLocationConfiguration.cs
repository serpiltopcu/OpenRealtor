using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using OpenRealtor.Domain.Configurations.Base;
using OpenRealtor.Domain.Entities.Property;
using OpenRealtor.Domain.Interfaces;

namespace OpenRealtor.Domain.Configurations.Property;

public class PropertyLocationConfiguration(IHelperService helperService) : BaseDmlEntityConfiguration<PropertyLocation>(helperService)
{
    public new void Configure(EntityTypeBuilder<PropertyLocation> builder)
    {
        
        builder.ToTable("PropertyLocations");

         
        builder.HasKey(pl => pl.Id);

        builder.HasOne(bg => bg.Property)
              .WithMany()
              .HasForeignKey(bg => bg.PropertyId)
              .IsRequired();

        builder.Property(pl => pl.Lat)
               .IsRequired()
                   .HasColumnType(helperService.GetColumnType(helperService.GetDecimalType(10, 7)));

        builder.Property(pl => pl.Lng)
               .IsRequired()
                .HasColumnType(helperService.GetColumnType(helperService.GetDecimalType(10, 7)));

        builder.Property(pl => pl.Country)
               .IsRequired()
                .HasColumnType(helperService.GetColumnType(helperService.GetStringType()))
               .HasMaxLength(100);

        builder.Property(pl => pl.City)
               .IsRequired()
                .HasColumnType(helperService.GetColumnType(helperService.GetStringType()))
               .HasMaxLength(100);
    }
}

