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

public class PropertyFeatureConfiguration(IHelperService helperService) : BaseEntityConfiguration<PropertyFeature>(helperService)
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
                .HasColumnType(helperService.GetColumnType(helperService.GetStringType()))
               .HasMaxLength(100);

        builder.Property(pf => pf.ParameterValue)
                .IsRequired()
                 .HasColumnType(helperService.GetColumnType(helperService.GetStringType()))
               .HasMaxLength(255);
    }
}
