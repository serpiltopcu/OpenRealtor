using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using OpenRealtor.Domain.Configurations.Base;
using OpenRealtor.Domain.Entities.Users;

namespace OpenRealtor.Domain.Configurations.Users;


public class BuyerGroupConfiguration(string providerName) : BaseDmlEntityConfiguration<BuyerGroup>(providerName)
{
    public override void Configure(EntityTypeBuilder<BuyerGroup> builder)
    {
        base.Configure(builder);
        builder.ToTable("BuyerGroups");

        builder.HasOne(bg => bg.Property)
               .WithMany()
               .HasForeignKey(bg => bg.PropertyId)
               .IsRequired().OnDelete(DeleteBehavior.NoAction);

        builder.HasOne(bg => bg.User)
               .WithMany()
               .HasForeignKey(bg => bg.UserId)
               .IsRequired().OnDelete(DeleteBehavior.NoAction);
    }
}