using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore;
using OpenRealtor.Domain.Entities.Users;
using OpenRealtor.Domain.Configurations.Base;
using OpenRealtor.Domain.Interfaces;
using OpenRealtor.Domain.Helpers;
using OpenRealtor.Domain.Entities.Logs.UserLogss;
using OpenRealtor.Domain.Configurations.Log.BaseLog;

namespace OpenRealtor.Domain.Configurations.Logs.UserLogs;

public class UserLogConfiguration(string providerName) : BaseLogEntityConfiguration<UserLog>(providerName)
{
    public override void Configure(EntityTypeBuilder<UserLog> builder)
    {
        base.Configure(builder);

        builder.ToTable("Users");

        builder.Property(u => u.Name)
               .IsRequired()
               .HasColumnType(HelperService.GetColumnType(HelperService.GetStringType(100), providerName));

        builder.Property(u => u.LastName)
               .IsRequired()
               .HasColumnType(HelperService.GetColumnType(HelperService.GetStringType(100), providerName));

        builder.Property(u => u.Email)
               .IsRequired()
                .HasColumnType(HelperService.GetColumnType(HelperService.GetStringType(100), providerName));

        builder.Property(u => u.PhoneNumber)
               .IsRequired()
               .HasColumnType(HelperService.GetColumnType(HelperService.GetStringType(15), providerName));

        builder.Property(u => u.Password)
            .HasColumnType(HelperService.GetColumnType(HelperService.GetStringType(250), providerName))
               .IsRequired();

        builder.Property(u => u.RoleTypeKey).HasColumnType(HelperService.GetColumnType(HelperService.GetStringType(50), providerName))
               .IsRequired();

        builder.Property(u => u.StatusKey).HasColumnType(HelperService.GetColumnType(HelperService.GetStringType(50), providerName))
               .IsRequired();
    }
}
