using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore;
using OpenRealtor.Domain.Entities.Base;
using Microsoft.EntityFrameworkCore.Storage;
using OpenRealtor.Domain.Interfaces;
using OpenRealtor.Domain.Helpers;
using OpenRealtor.Domain.Entities.Logs.BaseLog;

namespace OpenRealtor.Domain.Configurations.Log.BaseLog
{
    public class BaseLogEntityConfiguration<T>(string providerName) : IEntityTypeConfiguration<T> where T : BaseLogEntity
    {
        public virtual void Configure(EntityTypeBuilder<T> builder)
        {
            builder.HasKey(e => e.Id);

            builder.Property(e => e.CreatedDate)
                    .IsRequired()
                    .HasColumnType(HelperService.GetColumnType(HelperService.GetDatetimeType(), providerName))
                    .HasDefaultValueSql(HelperService.GetCurrentTimestampFunction(providerName));

            builder.Property(e => e.CreatedByUserId)
                   .IsRequired();

            builder.Property(e => e.DmlDate)
                    .HasColumnType(HelperService.GetColumnType(HelperService.GetDatetimeType(), providerName))
                    .IsRequired()
                    .HasDefaultValueSql(HelperService.GetCurrentTimestampFunction(providerName));

            builder.Property(e => e.DmlUserId)
                    .IsRequired();

            builder.Property(e => e.DmlType)
                    .IsRequired()
                    .HasColumnType(HelperService.GetColumnType(HelperService.GetStringType(10), providerName))
                    .HasDefaultValue("I");

            builder.Property(e => e.LogDate)
                  .HasColumnType(HelperService.GetColumnType(HelperService.GetDatetimeType(), providerName))
                  .IsRequired()
                  .HasDefaultValueSql(HelperService.GetCurrentTimestampFunction(providerName));

            builder.Property(e => e.LogType)
                  .IsRequired()
                  .HasColumnType(HelperService.GetColumnType(HelperService.GetStringType(10), providerName))
                  .HasDefaultValue("I");
        }
    }
}
