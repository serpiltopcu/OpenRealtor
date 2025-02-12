using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using OpenRealtor.Domain.Configurations.Log.BaseLog;
using OpenRealtor.Domain.Logs.UserLogs;

namespace OpenRealtor.Domain.Configurations.Logs.UserLogs;


public class BuyerGroupLogConfiguration(string providerName) : BaseLogDmlEntityConfiguration<BuyerGroupLog>(providerName)
{
    public override void Configure(EntityTypeBuilder<BuyerGroupLog> builder)
    {
        base.Configure(builder);
        builder.ToTable("BuyerGroups");

        builder.Property(a => a.PropertyId)
               .IsRequired();

        builder.Property(bg => bg.UserId)
               .IsRequired();
    }
}