using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using OpenRealtor.Domain.Configurations.Base;
using OpenRealtor.Domain.Entities.General;
using OpenRealtor.Domain.Helpers;

namespace OpenRealtor.Domain.Configurations.General
{
    public class ReferralSourceConfiguration(string providerName) : BaseEntityConfiguration<ReferralSource>(providerName)
    {
        public override void Configure(EntityTypeBuilder<ReferralSource> builder)
        {
            base.Configure(builder);

            builder.ToTable("ReferralSources");
            builder.Property(a => a.OfferId).IsRequired();

            builder.Property(f => f.SourceKey)
                   .IsRequired()
                   .HasColumnType(HelperService.GetColumnType(HelperService.GetStringType(50), providerName));

            builder.Property(f => f.OtherText)
                    .IsRequired()
                    .HasColumnType(HelperService.GetColumnType(HelperService.GetStringType(250), providerName));
        }
    }
}
