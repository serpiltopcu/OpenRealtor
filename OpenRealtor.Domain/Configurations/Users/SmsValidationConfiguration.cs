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

public class SmsValidationConfiguration(string providerName) : BaseDmlEntityConfiguration<SmsValidation>(providerName)
{
    public override void Configure(EntityTypeBuilder<SmsValidation> builder)
    {
        base.Configure(builder);
        builder.ToTable("SmsValidation");

        builder.HasOne(bgm => bgm.User)
               .WithMany()
               .HasForeignKey(bgm => bgm.UserId).IsRequired();

        builder.Property(u => u.Code)
             .IsRequired()
             .HasColumnType(HelperService.GetColumnType(HelperService.GetStringType(100), providerName));

        builder.Property(e => e.Message)
            .IsRequired()
            .HasColumnType(HelperService.GetColumnType(HelperService.GetStringType(250), providerName));

        builder.Property(e => e.IsUsed);

        builder.Property(e => e.ExpireDate)
             .HasColumnType(HelperService.GetColumnType(HelperService.GetDatetimeType(), providerName));

    }
}