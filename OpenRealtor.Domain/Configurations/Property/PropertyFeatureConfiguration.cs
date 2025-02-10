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
    public  override void Configure(EntityTypeBuilder<PropertyFeature> builder)
    {
        base.Configure(builder);
        builder.ToTable("PropertyFeatures");

        builder.HasOne(bg => bg.Property)
              .WithMany()
              .HasForeignKey(bg => bg.PropertyId)
              .IsRequired();

        builder.Property(pf => pf.ParameterKey)
               .IsRequired()
                .HasColumnType(HelperService.GetColumnType(HelperService.GetStringType(100), providerName));

        builder.Property(pf => pf.ParameterValue)
                .IsRequired()
                 .HasColumnType(HelperService.GetColumnType(HelperService.GetStringType(250), providerName));
    }
}
