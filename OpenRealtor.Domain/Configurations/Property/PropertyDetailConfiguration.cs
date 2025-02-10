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

namespace OpenRealtor.Domain.Configurations.Property;

public class PropertyDetailConfiguration(string providerName) : BaseEntityConfiguration<PropertyDetail>(providerName)
{
    public override void Configure(EntityTypeBuilder<PropertyDetail> builder)
    {
        base.Configure(builder);
        builder.ToTable("PropertyDetails");

        
        builder.HasOne(bg => bg.Property)
               .WithMany()
               .HasForeignKey(bg => bg.PropertyId)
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
