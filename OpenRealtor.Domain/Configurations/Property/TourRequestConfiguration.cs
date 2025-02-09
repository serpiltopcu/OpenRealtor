using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore;
using OpenRealtor.Domain.Entities.Property;
using OpenRealtor.Domain.Helpers;
using OpenRealtor.Domain.Interfaces;
using OpenRealtor.Domain.Configurations.Base;

namespace OpenRealtor.Domain.Configurations.Property;

public class TourRequestConfiguration(IHelperService helperService) : BaseDmlEntityConfiguration<TourRequest>(helperService)
{
    public void Configure(EntityTypeBuilder<TourRequest> builder)
    {
        builder.ToTable("TourRequests");

        builder.HasKey(tr => tr.Id);

        builder.HasOne(bg => bg.Property)
              .WithMany()
              .HasForeignKey(bg => bg.PropertyId)
              .IsRequired();

        builder.HasOne(bg => bg.User)
               .WithMany()
               .HasForeignKey(bg => bg.UserId)
               .IsRequired();

        builder.Property(tr => tr.RequestDate)
              .IsRequired()
                  .HasColumnType(helperService.GetColumnType(helperService.GetDatetimeType())); ;

        builder.Property(tr => tr.StatusKey)
               .IsRequired()
                .HasColumnType(helperService.GetColumnType(helperService.GetStringType()))
               .HasMaxLength(50);

        builder.Property(tr => tr.Note)
            .HasColumnType(helperService.GetColumnType(helperService.GetStringType()))
               .HasMaxLength(2000);
    }
}
