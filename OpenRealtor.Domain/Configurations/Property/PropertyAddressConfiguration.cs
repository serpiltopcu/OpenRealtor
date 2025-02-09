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

namespace OpenRealtor.Domain.Configurations.Property;

public class PropertyAddressConfiguration(string providerName) : BaseEntityConfiguration<PropertyAddress>(providerName)
{
    public new void Configure(EntityTypeBuilder<PropertyAddress> builder)
    {
        
        builder.ToTable("PropertyAddresses");

         
        builder.HasKey(pa => pa.Id);

        builder.HasOne(bg => bg.Property)
              .WithMany()
              .HasForeignKey(bg => bg.PropertyId)
              .IsRequired();

        builder.Property(pa => pa.Address)
                .IsRequired()
                .HasColumnType(HelperService.GetColumnType(HelperService.GetStringType(), providerName))
                .HasMaxLength(500);

        builder.Property(pa => pa.City)
               .IsRequired()
                .HasColumnType(HelperService.GetColumnType(HelperService.GetStringType(), providerName))
               .HasMaxLength(100);

        builder.Property(pa => pa.State)
               .IsRequired().HasColumnType(HelperService.GetColumnType(HelperService.GetStringType(), providerName))
               .HasMaxLength(100);

        builder.Property(pa => pa.ZipCode)
               .IsRequired().HasColumnType(HelperService.GetColumnType(HelperService.GetStringType(), providerName))
               .HasMaxLength(20);

        builder.Property(pa => pa.Country)
               .IsRequired().HasColumnType(HelperService.GetColumnType(HelperService.GetStringType(), providerName))
               .HasMaxLength(100);
    }
}
