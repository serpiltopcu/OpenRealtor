using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using OpenRealtor.Domain.Configurations.Log.BaseLog;
using OpenRealtor.Domain.Entities.Logs.GuideLogs;
using OpenRealtor.Domain.Helpers;

namespace OpenRealtor.Domain.Configurations.Log.GuideLogs
{
    public class GuideDetailAttachmentLogConfiguration(string providerName) : BaseLogDmlEntityConfiguration<GuideDetailAttachmentLog>(providerName)
    {
        public override void Configure(EntityTypeBuilder<GuideDetailAttachmentLog> builder)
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
