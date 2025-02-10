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
        public override void Configure(EntityTypeBuilder<Guide> builder)
        {
            base.Configure(builder);

            builder.ToTable("Guides");

            builder.Property(g => g.Title)
            .IsRequired()
            .HasColumnType(HelperService.GetColumnType(HelperService.GetStringType(100), providerName));

            builder.Property(g => g.Description)
                .IsRequired()
                .HasColumnType(HelperService.GetColumnType(HelperService.GetStringType(500), providerName));

            builder.Property(g => g.Order)
                   .IsRequired();
        }
    }
}
