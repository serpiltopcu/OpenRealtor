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

public class EmailValidationConfirmation(string providerName) : BaseDmlEntityConfiguration<EmailValidation>(providerName)
{
    public override void Configure(EntityTypeBuilder<EmailValidation> builder)
    {
        base.Configure(builder);
        builder.ToTable("EmailValidation");

        builder.Property(bgm => bgm.UserId);

        builder.Property(u => u.Code)
             .IsRequired()
             .HasColumnType(HelperService.GetColumnType(HelperService.GetStringType(100), providerName));

        builder.Property(u => u.Email)
            .IsRequired()
            .HasColumnType(HelperService.GetColumnType(HelperService.GetStringType(100), providerName));

        builder.Property(u => u.TypeKey)
            .IsRequired()
            .HasColumnType(HelperService.GetColumnType(HelperService.GetStringType(10), providerName));

        builder.Property(e => e.IsUsed);

        builder.Property(e => e.ExpireDate)
             .HasColumnType(HelperService.GetColumnType(HelperService.GetDatetimeType(), providerName));

    }
}