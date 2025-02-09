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

namespace OpenRealtor.Domain.Configurations.Users;

public class UserConfiguration(IHelperService helperService) : BaseEntityConfiguration<User>(helperService)
{
    public new void Configure(EntityTypeBuilder<User> builder)
    {
        base.Configure(builder);

        builder.ToTable("Users");

        builder.Property(u => u.Name)
               .IsRequired()
               .HasColumnType(helperService.GetColumnType(helperService.GetStringType()))
               .HasMaxLength(100);

        builder.Property(u => u.LastName)
               .IsRequired()
               .HasColumnType(helperService.GetColumnType(helperService.GetStringType()))
               .HasMaxLength(100);

        builder.Property(u => u.Email)
               .IsRequired()
.HasColumnType(helperService.GetColumnType(helperService.GetStringType()))
.HasMaxLength(255);

        builder.Property(u => u.PhoneNumber)
               .IsRequired()
               .HasColumnType(helperService.GetColumnType(helperService.GetStringType()))
               .HasMaxLength(15);

        builder.Property(u => u.Password)
            .HasColumnType(helperService.GetColumnType(helperService.GetStringType()))
            .HasMaxLength(255)
               .IsRequired();

        builder.Property(u => u.RoleTypeKey).HasColumnType(helperService.GetColumnType(helperService.GetStringType()))
            .HasMaxLength(50)
               .IsRequired();

        builder.Property(u => u.StatusKey).HasColumnType(helperService.GetColumnType(helperService.GetStringType()))
            .HasMaxLength(50)
               .IsRequired();
    }
}
