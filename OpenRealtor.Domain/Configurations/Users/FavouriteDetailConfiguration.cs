using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using OpenRealtor.Domain.Configurations.Base;
using OpenRealtor.Domain.Entities.Users;

namespace OpenRealtor.Domain.Configurations.Users
{
    public class FavouriteDetailConfiguration(string providerName) : BaseEntityConfiguration<FavouriteDetail>(providerName)
    {
        public override void Configure(EntityTypeBuilder<FavouriteDetail> builder)
        {
            base.Configure(builder);
            builder.ToTable("FavouriteDetails");

            builder.Property(fd => fd.FavouriteId).IsRequired();

            builder.Property(fd => fd.PropertyId).IsRequired();

            builder.Property(fd => fd.IsActive)
                   .IsRequired();
        }
    }
}
