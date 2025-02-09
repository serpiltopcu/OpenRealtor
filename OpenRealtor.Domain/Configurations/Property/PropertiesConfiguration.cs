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

public class PropertiesConfiguration(IHelperService helperService) : BaseEntityConfiguration<Properties>(helperService)
{
    public new void Configure(EntityTypeBuilder<Properties> builder)
    {
        builder.ToTable("Properties");

        builder.HasKey(p => p.Id);

        builder.Property(p => p.Title)
               .IsRequired()
                .HasColumnType(helperService.GetColumnType(helperService.GetStringType()))
               .HasMaxLength(200);

        builder.Property(p => p.Description)
            .IsRequired()
            .HasColumnType(helperService.GetColumnType(helperService.GetLongStringType()));

        builder.Property(p => p.Price)
                .HasColumnType(helperService.GetColumnType(helperService.GetDecimalType(10, 2)))
               .IsRequired();

        builder.Property(p => p.StatusKey)
               .IsRequired()
                .HasColumnType(helperService.GetColumnType(helperService.GetStringType()))
               .HasMaxLength(50);

        builder.Property(p => p.TypeKey)
               .IsRequired()
                .HasColumnType(helperService.GetColumnType(helperService.GetStringType()))
               .HasMaxLength(50);

        builder.Property(p => p.ListingStatusKey)
               .IsRequired()
                .HasColumnType(helperService.GetColumnType(helperService.GetStringType()))
               .HasMaxLength(50);

        builder.Property(p => p.ListingTypeKey)
               .IsRequired()
                .HasColumnType(helperService.GetColumnType(helperService.GetStringType()))
               .HasMaxLength(50);

    }
}

