using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using OpenRealtor.Domain.Entities.Messages;
using OpenRealtor.Domain.Helpers;

namespace OpenRealtor.Domain.Configurations.Messages;

public class MessageDetailConfiguration(string providerName) : IEntityTypeConfiguration<MessageDetail>
{
    public void Configure(EntityTypeBuilder<MessageDetail> builder)
    {

        builder.ToTable("MessageDetails");

        builder.HasKey(d => d.Id);

        builder.Property(bg => bg.MessageId)
               .IsRequired();

        builder.Property(bg => bg.FromUserId)
               .IsRequired();

        builder.Property(bg => bg.ToUserId)
              .IsRequired();

        builder.Property(pa => pa.Text)
               .IsRequired()
               .HasColumnType(HelperService.GetColumnType(HelperService.GetStringType(500), providerName));

        builder.Property(pa => pa.StatusKey)
              .IsRequired()
              .HasColumnType(HelperService.GetColumnType(HelperService.GetStringType(10), providerName));

        builder.Property(e => e.CreatedDate)
               .IsRequired()
               .HasColumnType(HelperService.GetColumnType(HelperService.GetTimestampType(), providerName))
               .HasDefaultValueSql(HelperService.GetCurrentTimestampFunction(providerName));

        builder.Property(e => e.DmlDate)
                .HasColumnType(HelperService.GetColumnType(HelperService.GetTimestampType(), providerName));

    }
}