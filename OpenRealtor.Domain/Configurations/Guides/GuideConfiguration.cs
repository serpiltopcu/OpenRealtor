using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore;
using OpenRealtor.Domain.Entities.Guides;
using OpenRealtor.Domain.Helpers;
using OpenRealtor.Domain.Interfaces;
using OpenRealtor.Domain.Configurations.Base;

namespace OpenRealtor.Domain.Configurations.Guides
{

    public class GuideConfiguration(IHelperService helperService) : BaseDmlEntityConfiguration<Guide>(helperService)
    {
        public new void Configure(EntityTypeBuilder<Guide> builder)
        {
            
            builder.ToTable("Guides");

            builder.HasKey(g => g.Id);

            builder.Property(g => g.Title)
            .IsRequired()
            .HasColumnType(helperService.GetColumnType(helperService.GetStringType()))
            .HasMaxLength(100);

            builder.Property(g => g.Description)
                .IsRequired()
                .HasColumnType(helperService.GetColumnType(helperService.GetStringType()))
                   .HasMaxLength(500);

            builder.Property(g => g.Order)
                   .IsRequired();
        }
    }
}
