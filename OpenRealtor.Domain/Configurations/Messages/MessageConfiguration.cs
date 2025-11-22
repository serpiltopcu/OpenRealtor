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

        builder.Property(bg => bg.PropertyId)
            .IsRequired();

        builder.Property(bg => bg.SenderId)
               .IsRequired();

        builder.Property(bg => bg.ReceiverId)
              .IsRequired();

        builder.Property(e => e.CreatedDate)
                   .IsRequired()
                   .HasColumnType(HelperService.GetColumnType(HelperService.GetTimestampType(), providerName))
                   .HasDefaultValueSql(HelperService.GetCurrentTimestampFunction(providerName));
    }
}