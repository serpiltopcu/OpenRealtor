using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using OpenRealtor.Domain.Configurations.Base;
using OpenRealtor.Domain.Entities.Users;
using OpenRealtor.Domain.Helpers;

namespace OpenRealtor.Domain.Configurations.Users;

public class UserConfiguration(string providerName) : BaseEntityConfiguration<User>(providerName)
{
    public override void Configure(EntityTypeBuilder<User> builder)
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

        builder.Property(u => u.Address).HasColumnType(HelperService.GetColumnType(HelperService.GetStringType(300), providerName))
             .IsRequired();
    }
}
