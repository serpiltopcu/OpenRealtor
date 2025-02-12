using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using OpenRealtor.Domain.Configurations.Log.BaseLog;
using OpenRealtor.Domain.Entities.Logs.GuideLogs;
using OpenRealtor.Domain.Helpers;

namespace OpenRealtor.Domain.Configurations.Log.GuideLogs
{

    public class GuideLogConfiguration(string providerName) : BaseLogDmlEntityConfiguration<GuideLog>(providerName)
    {
        public override void Configure(EntityTypeBuilder<GuideLog> builder)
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
