using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using OpenRealtor.Domain.Configurations.Log.BaseLog;
using OpenRealtor.Domain.Entities.Logs.UserLogss;
using OpenRealtor.Domain.Helpers;

namespace OpenRealtor.Domain.Configurations.Logs.UserLogs
{
    public class BuyerGroupMemberLogConfiguration(string providerName) : BaseLogDmlEntityConfiguration<BuyerGroupMemberLog>(providerName)
    {
        public override void Configure(EntityTypeBuilder<BuyerGroupMemberLog> builder)
        {
            base.Configure(builder);
            builder.ToTable("BuyerGroupMembers");

            builder.Property(bgm => bgm.BuyerGroupId).IsRequired();

            builder.Property(u => u.Name)
                .IsRequired()
                .HasColumnType(HelperService.GetColumnType(HelperService.GetStringType(100), providerName));

            builder.Property(u => u.LastName)
                   .IsRequired()
                   .HasColumnType(HelperService.GetColumnType(HelperService.GetStringType(100), providerName));

            builder.Property(u => u.Email)
                   .IsRequired()
                    .HasColumnType(HelperService.GetColumnType(HelperService.GetStringType(100), providerName));
        }
    }
}
