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
    public class GuideDetailAttachmentConfiguration(string providerName) : BaseDmlEntityConfiguration<GuideDetailAttachment>(providerName)
    {
        public new void Configure(EntityTypeBuilder<GuideDetailAttachment> builder)
        {
            
            builder.ToTable("GuideDetailAttachments");

            builder.HasKey(gda => gda.Id);

            builder.HasOne(gda => gda.GuideDetail)
                   .WithMany()
                   .HasForeignKey(gda => gda.GuideDetailId).IsRequired();

            builder.Property(gda => gda.FileName)
            .IsRequired()
            .HasColumnType(HelperService.GetColumnType(HelperService.GetStringType(), providerName))
                   .HasMaxLength(255);

            builder.Property(gda => gda.FileUrl)
                   .IsRequired().HasColumnType(HelperService.GetColumnType(HelperService.GetStringType(), providerName))
                   .HasMaxLength(500);

            builder.Property(gda => gda.FileType)
                   .IsRequired().HasColumnType(HelperService.GetColumnType(HelperService.GetStringType(), providerName))
                   .HasMaxLength(50);

            builder.Property(gda => gda.FileSize)
                   .IsRequired().HasColumnType(HelperService.GetColumnType(HelperService.GetVarBinaryType(), providerName));

            builder.Property(gda => gda.Order)
                   .IsRequired();
        }
    }
}
