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

    public class GuideConfiguration(string providerName) : BaseDmlEntityConfiguration<Guide>(providerName)
    {
        public new void Configure(EntityTypeBuilder<Guide> builder)
        {
            
            builder.ToTable("Guides");

            builder.HasKey(g => g.Id);

            builder.Property(g => g.Title)
            .IsRequired()
            .HasColumnType(HelperService.GetColumnType(HelperService.GetStringType(), providerName))
            .HasMaxLength(100);

            builder.Property(g => g.Description)
                .IsRequired()
                .HasColumnType(HelperService.GetColumnType(HelperService.GetStringType(), providerName))
                   .HasMaxLength(500);

            builder.Property(g => g.Order)
                   .IsRequired();
        }
    }
}
