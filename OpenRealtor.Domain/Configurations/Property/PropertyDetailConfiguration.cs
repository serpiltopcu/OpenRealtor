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

namespace OpenRealtor.Domain.Configurations.Property;

public class PropertyDetailConfiguration(IHelperService helperService) : BaseEntityConfiguration<PropertyDetail>(helperService)
{
    public new void Configure(EntityTypeBuilder<PropertyDetail> builder)
    {
        
        builder.ToTable("PropertyDetails");

         
        builder.HasKey(pd => pd.Id);
        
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
                .HasColumnType(helperService.GetColumnType(helperService.GetDecimalType(10, 2)));

        builder.Property(pd => pd.SquareSize)
               .IsRequired()
                     .HasColumnType(helperService.GetColumnType(helperService.GetDecimalType(10, 2)));
    }
}
