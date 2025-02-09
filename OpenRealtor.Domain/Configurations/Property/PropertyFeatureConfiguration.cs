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

public class PropertyFeatureConfiguration(string providerName) : BaseEntityConfiguration<PropertyFeature>(providerName)
{
    public  new void Configure(EntityTypeBuilder<PropertyFeature> builder)
    {
        
        builder.ToTable("PropertyFeatures");

        builder.HasKey(pf => pf.Id);

        builder.HasOne(bg => bg.Property)
              .WithMany()
              .HasForeignKey(bg => bg.PropertyId)
              .IsRequired();

        builder.Property(pf => pf.ParameterKey)
               .IsRequired()
                .HasColumnType(HelperService.GetColumnType(HelperService.GetStringType(), providerName))
               .HasMaxLength(100);

        builder.Property(pf => pf.ParameterValue)
                .IsRequired()
                 .HasColumnType(HelperService.GetColumnType(HelperService.GetStringType(), providerName))
               .HasMaxLength(255);
    }
}
