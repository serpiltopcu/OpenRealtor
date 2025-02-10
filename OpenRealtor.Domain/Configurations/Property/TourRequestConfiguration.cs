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

public class TourRequestConfiguration(string providerName) : BaseDmlEntityConfiguration<TourRequest>(providerName)
{
    public override void Configure(EntityTypeBuilder<TourRequest> builder)
    {
        base.Configure(builder);
        builder.ToTable("TourRequests");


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
                  .HasColumnType(HelperService.GetColumnType(HelperService.GetDatetimeType(), providerName)); ;

        builder.Property(tr => tr.StatusKey)
               .IsRequired()
                .HasColumnType(HelperService.GetColumnType(HelperService.GetStringType(50), providerName));

        builder.Property(tr => tr.Note)
            .HasColumnType(HelperService.GetColumnType(HelperService.GetStringType(2000), providerName));
    }
}
