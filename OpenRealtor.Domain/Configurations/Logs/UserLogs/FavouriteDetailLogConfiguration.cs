using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore;
using OpenRealtor.Domain.Entities.Users;
using OpenRealtor.Domain.Interfaces;
using OpenRealtor.Domain.Configurations.Base;
using OpenRealtor.Domain.Configurations.Log.BaseLog;
using OpenRealtor.Domain.Entities.Logs.UserLogss;

namespace OpenRealtor.Domain.Configurations.Logs.UserLogs
{
    public class FavouriteDetailLogConfiguration(string providerName) : BaseLogEntityConfiguration<FavouriteDetailLog>(providerName)
    {
        public void Configure(EntityTypeBuilder<FavouriteDetailLog> builder)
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
