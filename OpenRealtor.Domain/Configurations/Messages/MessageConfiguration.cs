using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using OpenRealtor.Domain.Entities.Messages;
using OpenRealtor.Domain.Helpers;

namespace OpenRealtor.Domain.Configurations.Messages;

public class MessageConfiguration(string providerName) : IEntityTypeConfiguration<Message>
{
    public void Configure(EntityTypeBuilder<Message> builder)
    {

        builder.ToTable("Messages");

        builder.HasKey(d => d.Id);
        builder.HasOne(bg => bg.Property)
            .WithMany()
            .HasForeignKey(bg => bg.PropertyId)
            .IsRequired();

        builder.HasOne(bg => bg.Sender)
               .WithMany()
               .HasForeignKey(bg => bg.SenderId)
               .IsRequired();

        builder.HasOne(bg => bg.Receiver)
              .WithMany()
              .HasForeignKey(bg => bg.ReceiverId)
              .IsRequired();

        builder.Property(e => e.CreatedDate)
                   .IsRequired()
                   .HasColumnType(HelperService.GetColumnType(HelperService.GetDatetimeType(), providerName))
                   .HasDefaultValueSql(HelperService.GetCurrentTimestampFunction(providerName));
    }
}