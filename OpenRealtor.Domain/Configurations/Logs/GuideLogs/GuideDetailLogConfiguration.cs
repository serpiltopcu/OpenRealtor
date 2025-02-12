using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using OpenRealtor.Domain.Configurations.Log.BaseLog;
using OpenRealtor.Domain.Entities.Logs.GuideLogs;
using OpenRealtor.Domain.Helpers;

namespace OpenRealtor.Domain.Configurations.Log.GuideLogs
{

    public class GuideDetailLogConfiguration(string providerName) : BaseLogDmlEntityConfiguration<GuideDetailLog>(providerName)
    {
        public override void Configure(EntityTypeBuilder<GuideDetailLog> builder)
        {
            base.Configure(builder);
            builder.ToTable("GuideDetails");

            builder.Property(gd => gd.GuideId).IsRequired();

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
