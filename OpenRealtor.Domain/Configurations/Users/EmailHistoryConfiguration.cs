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

public class EmailHistoryConfiguration(string providerName) : BaseDmlEntityConfiguration<EmailHistory>(providerName)
{
    public override void Configure(EntityTypeBuilder<EmailHistory> builder)
    {
        base.Configure(builder);
        builder.ToTable("EmailHistories");

        builder.HasOne(bgm => bgm.User)
               .WithMany()
               .HasForeignKey(bgm => bgm.UserId).IsRequired();

        builder.Property(u => u.SenderEmail)
             .IsRequired()
             .HasColumnType(HelperService.GetColumnType(HelperService.GetStringType(100), providerName));


        builder.Property(e => e.RecipientEmail)
            .IsRequired()
            .HasColumnType(HelperService.GetColumnType(HelperService.GetStringType(250), providerName));

        builder.Property(e => e.Subject)
             .HasColumnType(HelperService.GetColumnType(HelperService.GetStringType(500), providerName));

        builder.Property(e => e.Body)
             .HasColumnType(HelperService.GetColumnType(HelperService.GetLongStringType(), providerName));

        builder.Property(e => e.StatusKey)
            .IsRequired()
            .HasColumnType(HelperService.GetColumnType(HelperService.GetStringType(50), providerName));

        builder.Property(e => e.ErrorMessage)
            .HasColumnType(HelperService.GetColumnType(HelperService.GetLongStringType(), providerName))
            .IsRequired(false);

        builder.Property(e => e.SentDate)
             .HasColumnType(HelperService.GetColumnType(HelperService.GetDatetimeType(), providerName));

        builder.Property(e => e.AttachmentUrls)
             .HasColumnType(HelperService.GetColumnType(HelperService.GetLongStringType(), providerName));


    }
}