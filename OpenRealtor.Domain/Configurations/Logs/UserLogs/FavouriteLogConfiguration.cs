using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore;
using OpenRealtor.Domain.Entities.Users;
using OpenRealtor.Domain.Helpers;
using OpenRealtor.Domain.Interfaces;
using OpenRealtor.Domain.Configurations.Base;
using OpenRealtor.Domain.Configurations.Log.BaseLog;
using OpenRealtor.Domain.Entities.Logs.UserLogss;

namespace OpenRealtor.Domain.Configurations.Logs.UserLogs
{
    public class FavouriteLogConfiguration(string providerName) : BaseLogEntityConfiguration<FavouriteLog>(providerName)
    {
        public override void Configure(EntityTypeBuilder<FavouriteLog> builder)
        {
            base.Configure(builder);

            builder.ToTable("Favourites");
             

            builder.Property(f => f.UserId).IsRequired();

            builder.Property(f => f.Title)
                   .IsRequired()
                   .HasColumnType(HelperService.GetColumnType(HelperService.GetStringType(250), providerName));

            builder.Property(f => f.IsActive)
                   .IsRequired();
        }
    }
}
