using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore;
using OpenRealtor.Domain.Entities.Guides;
using OpenRealtor.Domain.Interfaces;
using OpenRealtor.Domain.Configurations.Base;

namespace OpenRealtor.Domain.Configurations.Guides
{

    public class GuideDetailConfiguration(IHelperService helperService) : BaseDmlEntityConfiguration<GuideDetail>(helperService)
    {
        public new void Configure(EntityTypeBuilder<GuideDetail> builder)
        {
            
            builder.ToTable("GuideDetails");

            builder.HasKey(gd => gd.Id);

            builder.HasOne(gd => gd.Guide)
                   .WithMany()
                   .HasForeignKey(gd => gd.GuideId);

            builder.Property(gd => gd.Title)
                   .IsRequired()
                   .HasColumnType(helperService.GetColumnType(helperService.GetStringType()))
                   .HasMaxLength(100);


            builder.Property(gd => gd.Description)
                .HasColumnType(helperService.GetColumnType(helperService.GetLongStringType()));

            builder.Property(gd => gd.Order)
                   .IsRequired();

            builder.Property(gd => gd.Icon).HasColumnType(helperService.GetColumnType(helperService.GetStringType()))
                   .HasMaxLength(100);
        }
    }
}
