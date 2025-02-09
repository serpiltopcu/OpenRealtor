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

namespace OpenRealtor.Domain.Configurations.Users;

public class UserConfiguration(string providerName) : BaseEntityConfiguration<User>(providerName)
{
    public new void Configure(EntityTypeBuilder<User> builder)
    {
        base.Configure(builder);

        builder.ToTable("Users");

        builder.Property(u => u.Name)
               .IsRequired()
               .HasColumnType(HelperService.GetColumnType(HelperService.GetStringType(), providerName))
               .HasMaxLength(100);

        builder.Property(u => u.LastName)
               .IsRequired()
               .HasColumnType(HelperService.GetColumnType(HelperService.GetStringType(), providerName))
               .HasMaxLength(100);

        builder.Property(u => u.Email)
               .IsRequired()
                .HasColumnType(HelperService.GetColumnType(HelperService.GetStringType(), providerName))
                .HasMaxLength(255);

        builder.Property(u => u.PhoneNumber)
               .IsRequired()
               .HasColumnType(HelperService.GetColumnType(HelperService.GetStringType(), providerName))
               .HasMaxLength(15);

        builder.Property(u => u.Password)
            .HasColumnType(HelperService.GetColumnType(HelperService.GetStringType(), providerName))
            .HasMaxLength(255)
               .IsRequired();

        builder.Property(u => u.RoleTypeKey).HasColumnType(HelperService.GetColumnType(HelperService.GetStringType(), providerName))
            .HasMaxLength(50)
               .IsRequired();

        builder.Property(u => u.StatusKey).HasColumnType(HelperService.GetColumnType(HelperService.GetStringType(), providerName))
            .HasMaxLength(50)
               .IsRequired();
    }
}
