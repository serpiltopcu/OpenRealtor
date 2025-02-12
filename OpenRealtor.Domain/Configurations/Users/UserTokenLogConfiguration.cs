using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using OpenRealtor.Domain.Configurations.Base;
using OpenRealtor.Domain.Entities.Users;
using OpenRealtor.Domain.Helpers;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OpenRealtor.Domain.Configurations.Users;

public class UserTokenLogConfiguration(string providerName) : BaseEntityConfiguration<UserTokenLog>(providerName)
{
    public override void Configure(EntityTypeBuilder<UserTokenLog> builder)
    {
        base.Configure(builder);

        builder.ToTable("UserTokenLogs");

        builder.HasOne(fd => fd.User)
                .WithMany()
                .HasForeignKey(fd => fd.UserId).IsRequired();

        builder.Property(u => u.ClientIp)
               .HasColumnType(HelperService.GetColumnType(HelperService.GetStringType(100), providerName));

        builder.Property(u => u.DeviceId)
               .IsRequired()
               .HasColumnType(HelperService.GetColumnType(HelperService.GetStringType(150), providerName));

        builder.Property(u => u.Language)
            .HasColumnType(HelperService.GetColumnType(HelperService.GetStringType(50), providerName));

        builder.Property(u => u.TokenCode)
            .IsRequired()
            .HasColumnType(HelperService.GetColumnType(HelperService.GetStringType(150), providerName));

        builder.Property(u => u.LoginDate)
            .IsRequired()
            .HasColumnType(HelperService.GetColumnType(HelperService.GetTimestampType(), providerName));

        builder.Property(u => u.ExpireDate)
           .IsRequired()
           .HasColumnType(HelperService.GetColumnType(HelperService.GetTimestampType(), providerName));

        builder.Property(u => u.LoginDate)
           .IsRequired()
           .HasColumnType(HelperService.GetColumnType(HelperService.GetTimestampType(), providerName));

        builder.Property(u => u.IsActive)
           .IsRequired();
    }
}