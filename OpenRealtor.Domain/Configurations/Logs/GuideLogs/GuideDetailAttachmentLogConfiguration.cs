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
using OpenRealtor.Domain.Entities.Logs.GuideLogs;
using OpenRealtor.Domain.Configurations.Log.BaseLog;

namespace OpenRealtor.Domain.Configurations.Log.GuideLogs
{
    public class GuideDetailAttachmentLogConfiguration(string providerName) : BaseLogDmlEntityConfiguration<GuideDetailAttachmentLog>(providerName)
    {
        public  override void Configure(EntityTypeBuilder<GuideDetailAttachmentLog> builder)
        {
            base.Configure(builder);
            builder.ToTable("GuideDetailAttachments");

            builder.Property(gda => gda.GuideDetailId).IsRequired();

            builder.Property(gda => gda.FileName)
            .IsRequired()
            .HasColumnType(HelperService.GetColumnType(HelperService.GetStringType(250), providerName));

            builder.Property(gda => gda.FileUrl)
                   .IsRequired().HasColumnType(HelperService.GetColumnType(HelperService.GetStringType(500), providerName));

            builder.Property(gda => gda.FileType)
                   .IsRequired().HasColumnType(HelperService.GetColumnType(HelperService.GetStringType(50), providerName));

            builder.Property(gda => gda.FileSize)
                   .IsRequired().HasColumnType(HelperService.GetColumnType(HelperService.GetVarBinaryType(), providerName));

            builder.Property(gda => gda.Order)
                   .IsRequired();
        }
    }
}
