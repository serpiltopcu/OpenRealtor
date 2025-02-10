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
using OpenRealtor.Domain.Configurations.Log.BaseLog;
using OpenRealtor.Domain.Entities.Logs.PropertyLogs;

namespace OpenRealtor.Domain.Configurations.Logs.PropertyLogs;

public class TourRequestLogConfiguration(string providerName) : BaseLogDmlEntityConfiguration<TourRequestLog>(providerName)
{
    public override void Configure(EntityTypeBuilder<TourRequestLog> builder)
    {
        base.Configure(builder);
        builder.ToTable("TourRequests");


        builder.Property(bg => bg.PropertyId)
              .IsRequired();

        builder.Property(bg => bg.UserId)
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
