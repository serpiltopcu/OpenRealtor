using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using OpenRealtor.Domain.Configurations.Log.BaseLog;
using OpenRealtor.Domain.Entities.Logs.UserLogss;

namespace OpenRealtor.Domain.Configurations.Logs.UserLogs
{
    public class FavouriteDetailLogConfiguration(string providerName) : BaseLogEntityConfiguration<FavouriteDetailLog>(providerName)
    {
        public void Configure(EntityTypeBuilder<FavouriteDetailLog> builder)
        {
            base.Configure(builder);
            builder.ToTable("_LogFavouriteDetails");

            builder.Property(fd => fd.FavouriteId).IsRequired();

            builder.Property(fd => fd.PropertyId).IsRequired();

            builder.Property(fd => fd.IsActive)
                   .IsRequired();
        }
    }
}
