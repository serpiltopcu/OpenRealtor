using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using OpenRealtor.Domain.Configurations.Base;
using OpenRealtor.Domain.Entities.Messages;
using OpenRealtor.Domain.Entities.Offers;
using OpenRealtor.Domain.Helpers;

namespace OpenRealtor.Domain.Configurations.Messages;

public class MessageDetailConfiguration(string providerName) : IEntityTypeConfiguration<MessageDetail>
{
    public  void Configure(EntityTypeBuilder<MessageDetail> builder)
    {

        builder.ToTable("MessageDetails");

        builder.HasKey(d => d.Id);

        builder.HasOne(bg => bg.Message)
               .WithMany()
               .HasForeignKey(bg => bg.MessageId)
               .IsRequired();

        builder.HasOne(bg => bg.FromUser)
               .WithMany()
               .HasForeignKey(bg => bg.FromUserId)
               .IsRequired();

        builder.HasOne(bg => bg.ToUser)
              .WithMany()
              .HasForeignKey(bg => bg.ToUserId)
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