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
using OpenRealtor.Domain.Helpers;

namespace OpenRealtor.Domain.Configurations.Guides
{

    public class GuideDetailConfiguration(string providerName) : BaseDmlEntityConfiguration<GuideDetail>(providerName)
    {
        public  override void Configure(EntityTypeBuilder<GuideDetail> builder)
        {
            base.Configure(builder);
            builder.ToTable("GuideDetails");

            builder.HasOne(gd => gd.Guide)
                   .WithMany()
                   .HasForeignKey(gd => gd.GuideId).IsRequired();

            builder.Property(gd => gd.Title)
                   .IsRequired()
                   .HasColumnType(HelperService.GetColumnType(HelperService.GetStringType(100), providerName));


            builder.Property(gd => gd.Description)
                .HasColumnType(HelperService.GetColumnType(HelperService.GetLongStringType(), providerName));

            builder.Property(gd => gd.Order)
                   .IsRequired();

            builder.Property(gd => gd.Icon).HasColumnType(HelperService.GetColumnType(HelperService.GetStringType(100), providerName));
        }
    }
}
