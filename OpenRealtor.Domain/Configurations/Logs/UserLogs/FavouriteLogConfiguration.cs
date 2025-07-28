using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using OpenRealtor.Domain.Configurations.Log.BaseLog;
using OpenRealtor.Domain.Entities.Logs.UserLogss;
using OpenRealtor.Domain.Helpers;

namespace OpenRealtor.Domain.Configurations.Logs.UserLogs
{
    public class FavouriteLogConfiguration(string providerName) : BaseLogEntityConfiguration<FavouriteLog>(providerName)
    {
        public override void Configure(EntityTypeBuilder<FavouriteLog> builder)
        {
            base.Configure(builder);

            builder.ToTable("_LogFavourites");


            builder.Property(f => f.UserId).IsRequired();

            builder.Property(f => f.Title)
                   .IsRequired()
                   .HasColumnType(HelperService.GetColumnType(HelperService.GetStringType(250), providerName));

            builder.Property(f => f.IsActive)
                   .IsRequired();
        }
    }
}
