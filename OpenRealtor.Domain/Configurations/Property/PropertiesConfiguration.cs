using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using OpenRealtor.Domain.Configurations.Base;
using OpenRealtor.Domain.Entities.Property;
using OpenRealtor.Domain.Helpers;
using OpenRealtor.Domain.Interfaces;

namespace OpenRealtor.Domain.Configurations.Property;

public class PropertiesConfiguration(string providerName) : BaseEntityConfiguration<Properties>(providerName)
{
    public new void Configure(EntityTypeBuilder<Properties> builder)
    {
        builder.ToTable("Properties");

        builder.HasKey(p => p.Id);

        builder.Property(p => p.Title)
               .IsRequired()
                .HasColumnType(HelperService.GetColumnType(HelperService.GetStringType(), providerName))
               .HasMaxLength(200);

        builder.Property(p => p.Description)
            .IsRequired()
            .HasColumnType(HelperService.GetColumnType(HelperService.GetLongStringType(), providerName));

        builder.Property(p => p.Price)
                .HasColumnType(HelperService.GetColumnType(HelperService.GetDecimalType(10, 2), providerName))
               .IsRequired();

        builder.Property(p => p.StatusKey)
               .IsRequired()
                .HasColumnType(HelperService.GetColumnType(HelperService.GetStringType(), providerName))
               .HasMaxLength(50);

        builder.Property(p => p.TypeKey)
               .IsRequired()
                .HasColumnType(HelperService.GetColumnType(HelperService.GetStringType(), providerName))
               .HasMaxLength(50);

        builder.Property(p => p.ListingStatusKey)
               .IsRequired()
                .HasColumnType(HelperService.GetColumnType(HelperService.GetStringType(), providerName))
               .HasMaxLength(50);

        builder.Property(p => p.ListingTypeKey)
               .IsRequired()
                .HasColumnType(HelperService.GetColumnType(HelperService.GetStringType(), providerName))
               .HasMaxLength(50);

    }
}

