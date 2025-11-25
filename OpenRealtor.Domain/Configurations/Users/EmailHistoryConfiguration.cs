using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using OpenRealtor.Domain.Configurations.Base;
using OpenRealtor.Domain.Entities.Users;
using OpenRealtor.Domain.Helpers;

namespace OpenRealtor.Domain.Configurations.Users;

public class EmailHistoryConfiguration(string providerName) : BaseDmlEntityConfiguration<EmailHistory>(providerName)
{
    public override void Configure(EntityTypeBuilder<EmailHistory> builder)
    {
        base.Configure(builder);
        builder.ToTable("EmailHistories");

        builder.Property(bgm => bgm.UserId);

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

        builder.Property(e => e.AttachmentIds)
             .HasColumnType(HelperService.GetColumnType(HelperService.GetStringType(300), providerName));

        builder.Property(e => e.UniqueKey)
             .HasColumnType(HelperService.GetColumnType(HelperService.GetStringType(300), providerName));


    }
}